import { CreateOrderRequest, MenuItem, CartItem } from "./types.js";
import { menuService } from "./menu-service.js";
import { utils } from "./utils.js";
import { orderService } from "./order-service.js";

class OrderCreatePage {
    private cart: CartItem[] = [];
    private menuItems: MenuItem[] = [];

    async init(): Promise<void> {
        await this.loadMenuItems();
        this.setupEventListeners();
    }

    private async loadMenuItems(): Promise<void> {
        try {
            const response = await menuService.getAllMenuItems();
            if (response.success) {
                this.menuItems = response.data;
                this.renderMenuItems();
            } else {
                utils.showToast('error', 'Failed to load menu items');
            }
        } catch (error) {
            utils.showToast('error', 'Error loading menu items');
        }
    }   

    private renderMenuItems(): void {
        const container = document.getElementById('menuItems');
        if (!container) return;

        container.innerHTML = '';

        this.menuItems.forEach(item => {
            const card = this.createMenuItemCard(item);
            container.appendChild(card);
        });
    }

    private createMenuItemCard(item: MenuItem): HTMLElement {
        const div = document.createElement('div');
        div.className = 'bg-white rounded-lg shadow-sm p-4 hover:shadow-md transition-shadow';
        div.innerHTML = `
            <div class="flex items-start justify-between">
                <div class="flex-1">
                    <h3 class="font-semibold text-gray-900">${item.itemName}</h3>
                    <p class="text-sm text-gray-600 mt-1">${item.description || ''}</p>
                    <p class="text-lg font-bold text-indigo-600 mt-2">${utils.formatCurrency(item.price)}</p>
                </div>
                <img src="${item.imageUrl || '/images/default-food.jpg'}"
                     alt="${item.itemName}"
                     class="w-20 h-20 object-cover rounded-lg ml-4">
            </div>
            <div class="flex items-center gap-2 mt-4">
                <input type="number"
                       id="qty_${item.menuItemId}"
                       min="1"
                       value="1"
                       class="w-20 px-3 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-indigo-500 focus:border-transparent">
                <button onclick="orderCreatePage.addToCart(${item.menuItemId}, '${item.itemName}', ${item.price})"
                        class="flex-1 bg-indigo-600 text-white px-4 py-2 rounded-lg hover:bg-indigo-700 transition-colors">
                    Add to Order
                </button>
            </div>
        `;
        return div;
    }

    addToCart(menuItemId: number, itemName: string, price: number): void {
        const qtyInput = document.getElementById(`qty_${menuItemId}`) as HTMLInputElement;
        const quantity = parseInt(qtyInput?.value || '1');

        const existingIndex = this.cart.findIndex(item => item.menuItemId === menuItemId);

        if (existingIndex !== -1) {
            this.cart[existingIndex].quantity += quantity;
            this.cart[existingIndex].totalPrice = this.cart[existingIndex].quantity * price;
        } else {
            this.cart.push({
                menuItemId,
                itemName,
                quantity,
                unitPrice: price,
                totalPrice: price * quantity
            });
        }

        this.updateCartDisplay();
        utils.showToast('success', `${itemName} added to order`);
    }

    removeFromCart(index: number): void {
        this.cart.splice(index, 1);
        this.updateCartDisplay();
        utils.showToast('info', 'Item removed from order');
    }

    updateQuantity(index: number, newQuantity: number): void {
        if (newQuantity < 1) {
            this.removeFromCart(index);
            return;
        }

        this.cart[index].quantity = newQuantity;
        this.cart[index].totalPrice = this.cart[index].unitPrice * newQuantity;
        this.updateCartDisplay();
    }

    private updateCartDisplay(): void {
        const container = document.getElementById('cartItems');
        if (!container) return;

        if (this.cart.length === 0) {
            container.innerHTML = '<p class="text-gray-500 text-center py-4">No items in cart</p>';
            this.updateTotals(0, 0, 0);
            return;
        }

        container.innerHTML = this.cart.map((item, index) => `
            <div class="bg-gray-50 rounded-lg p-3 mb-2">
                <div class="flex justify-between items-start mb-2">
                    <div class="flex-1">
                        <h4 class="font-medium text-gray-900">${item.itemName}</h4>
                        <p class="text-sm text-gray-600">${utils.formatCurrency(item.unitPrice)} X ${item.quantity}</p>
                    </div>
                    <button onclick="orderCreatePage.removeFromCart(${index})"
                            class="text-red-500 hover:text-red-700">
                        <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12"></path>
                        </svg>
                    </button>
                </div>
                <div class="flex items-center justify-between">
                    <div class="flex items-center gap-2">
                        <button onclick="orderCreatePage.updateQuantity(${index}, ${item.quantity - 1})"
                                class="w-8 h-8 bg-white border border-gray-300 rounded-lg hover:bg-gray-100">-</button>
                        <span class="w-12 text-center font-medium">${item.quantity}</span>
                        <button onclick="orderCreatePage.updateQuantity(${index}, ${item.quantity + 1})"
                                class="w-8 h-8 bg-white border border-gray-300 rounded-lg hover:bg-gray-100">+</button>
                    </div>
                    <span class="font-bold text-indigo-600">${utils.formatCurrency(item.totalPrice)}</span>
                </div>
            </div>
        `).join('');

        const subtotal = this.cart.reduce((sum, item) => sum + item.totalPrice, 0);
        const tax = subtotal * 0.18;
        const total = subtotal + tax;
        this.updateTotals(subtotal, tax, total);
    }

    private updateTotals(subtotal: number, tax: number, total: number): void {
        const subtotalEl = document.getElementById('subtotal');
        const taxEl = document.getElementById('tax');
        const totalEl = document.getElementById('total');

        if (subtotalEl) subtotalEl.textContent = utils.formatCurrency(subtotal);
        if (taxEl) taxEl.textContent = utils.formatCurrency(tax);
        if (totalEl) totalEl.textContent = utils.formatCurrency(total);
    }

    private setupEventListeners(): void {
        const orderForm = document.getElementById('orderForm');
        if (orderForm) {
            orderForm.addEventListener('submit', (e) => this.handleSubmit(e));
        }

        const searchInput = document.getElementById('searchMenu') as HTMLInputElement;
        if (searchInput) {
            searchInput.addEventListener('input', utils.debounce(() => {
                this.filterMenuItems(searchInput.value);
            }, 300));
        }
    }

    private filterMenuItems(searchTerm: string): void {
        const filtered = this.menuItems.filter(item =>
            item.itemName.toLowerCase().includes(searchTerm.toLowerCase()) ||
            (item.description && item.description.toLowerCase().includes(searchTerm.toLowerCase()))
        );

        const container = document.getElementById('menuItems');
        if (!container) return;

        container.innerHTML = '';
        filtered.forEach(item => {
            const card = this.createMenuItemCard(item);
            container.appendChild(card);
        });
    }

    private async handleSubmit(event: Event): Promise<void> {
        event.preventDefault();

        if (this.cart.length === 0) {
            utils.showToast('error', 'Please add items to your order');
            return;
        }

        const orderTypeEl = document.getElementById('orderType') as HTMLSelectElement;
        if (!orderTypeEl || !orderTypeEl.value) {
            utils.showToast('error', 'Please select an order type');
            return;
        }

        const submitBtn = document.getElementById('submitOrder') as HTMLButtonElement;
        if (submitBtn) {
            submitBtn.disabled = true;
            submitBtn.innerHTML = '<span class="animate-spin mr-2">?</span>Processing...';
        }

        try {
            const request: CreateOrderRequest = {
                customerId: 1, // Get from session
                hotelId: 1, // Get from session
                orderType: orderTypeEl
                .value,
                specialInstructions: (document.getElementById('specialInstructions') as HTMLTextAreaElement)?.value || '',
                discountAmount: 0,
                createdBy: 1, // Get from session
                orderItems: this.cart.map(item => ({
                    menuItemId: item.menuItemId,
                    quantity: item.quantity,
                    specialRequest: ''
                }))
            };

            const response = await orderService.createOrder(request);

            if (response.success) {
                utils.showToast('success', 'Order created successfully!');
                setTimeout(() => {
                    window.location.href = `/Order/Details/${response.data.orderId}`;
                }, 1500);
            } else {
                utils.showToast('error', response.message);
                if (submitBtn) {
                    submitBtn.disabled = false;
                    submitBtn.innerHTML = 'Place Order';
                }
            }
        } catch (error) {
            utils.showToast('error', 'Failed to create order');
            if (submitBtn) {
                submitBtn.disabled = false;
                submitBtn.innerHTML = 'Place Order';
            }
        }
    }

}

const orderCreatePage = new OrderCreatePage();

(window as any).orderCreatePage = orderCreatePage;

document.addEventListener('DOMContentLoaded', () => {
    orderCreatePage.init();
});

// Show/hide room section based on order type
document.getElementById('orderType')?.addEventListener('change', (event) => {
    const select = event.target as HTMLSelectElement;
    const roomSection = document.getElementById('roomSection');

    if (!roomSection) return;

    if (select.value === 'RoomService') {
        roomSection.style.display = 'block';
    } else {
        roomSection.style.display = 'none';
    }
});


export { orderCreatePage }