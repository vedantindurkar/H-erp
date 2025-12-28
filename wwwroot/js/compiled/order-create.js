var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
var _a;
import { menuService } from "./menu-service.js";
import { utils } from "./utils.js";
import { orderService } from "./order-service.js";
class OrderCreatePage {
    constructor() {
        this.cart = [];
        this.menuItems = [];
    }
    init() {
        return __awaiter(this, void 0, void 0, function* () {
            yield this.loadMenuItems();
            this.setupEventListeners();
        });
    }
    loadMenuItems() {
        return __awaiter(this, void 0, void 0, function* () {
            try {
                const response = yield menuService.getAllMenuItems();
                if (response.success) {
                    this.menuItems = response.data;
                    this.renderMenuItems();
                }
                else {
                    utils.showToast('error', 'Failed to load menu items');
                }
            }
            catch (error) {
                utils.showToast('error', 'Error loading menu items');
            }
        });
    }
    renderMenuItems() {
        const container = document.getElementById('menuItems');
        if (!container)
            return;
        container.innerHTML = '';
        this.menuItems.forEach(item => {
            const card = this.createMenuItemCard(item);
            container.appendChild(card);
        });
    }
    createMenuItemCard(item) {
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
    addToCart(menuItemId, itemName, price) {
        const qtyInput = document.getElementById(`qty_${menuItemId}`);
        const quantity = parseInt((qtyInput === null || qtyInput === void 0 ? void 0 : qtyInput.value) || '1');
        const existingIndex = this.cart.findIndex(item => item.menuItemId === menuItemId);
        if (existingIndex !== -1) {
            this.cart[existingIndex].quantity += quantity;
            this.cart[existingIndex].totalPrice = this.cart[existingIndex].quantity * price;
        }
        else {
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
    removeFromCart(index) {
        this.cart.splice(index, 1);
        this.updateCartDisplay();
        utils.showToast('info', 'Item removed from order');
    }
    updateQuantity(index, newQuantity) {
        if (newQuantity < 1) {
            this.removeFromCart(index);
            return;
        }
        this.cart[index].quantity = newQuantity;
        this.cart[index].totalPrice = this.cart[index].unitPrice * newQuantity;
        this.updateCartDisplay();
    }
    updateCartDisplay() {
        const container = document.getElementById('cartItems');
        if (!container)
            return;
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
                        <p class="text-sm text-gray-600">${utils.formatCurrency(item.unitPrice)} � ${item.quantity}</p>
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
    updateTotals(subtotal, tax, total) {
        const subtotalEl = document.getElementById('subtotal');
        const taxEl = document.getElementById('tax');
        const totalEl = document.getElementById('total');
        if (subtotalEl)
            subtotalEl.textContent = utils.formatCurrency(subtotal);
        if (taxEl)
            taxEl.textContent = utils.formatCurrency(tax);
        if (totalEl)
            totalEl.textContent = utils.formatCurrency(total);
    }
    setupEventListeners() {
        const orderForm = document.getElementById('orderForm');
        if (orderForm) {
            orderForm.addEventListener('submit', (e) => this.handleSubmit(e));
        }
        const searchInput = document.getElementById('searchMenu');
        if (searchInput) {
            searchInput.addEventListener('input', utils.debounce(() => {
                this.filterMenuItems(searchInput.value);
            }, 300));
        }
    }
    filterMenuItems(searchTerm) {
        const filtered = this.menuItems.filter(item => item.itemName.toLowerCase().includes(searchTerm.toLowerCase()) ||
            (item.description && item.description.toLowerCase().includes(searchTerm.toLowerCase())));
        const container = document.getElementById('menuItems');
        if (!container)
            return;
        container.innerHTML = '';
        filtered.forEach(item => {
            const card = this.createMenuItemCard(item);
            container.appendChild(card);
        });
    }
    handleSubmit(event) {
        return __awaiter(this, void 0, void 0, function* () {
            var _a;
            event.preventDefault();
            if (this.cart.length === 0) {
                utils.showToast('error', 'Please add items to your order');
                return;
            }
            const orderTypeEl = document.getElementById('orderType');
            if (!orderTypeEl || !orderTypeEl.value) {
                utils.showToast('error', 'Please select an order type');
                return;
            }
            const submitBtn = document.getElementById('submitOrder');
            if (submitBtn) {
                submitBtn.disabled = true;
                submitBtn.innerHTML = '<span class="animate-spin mr-2">?</span>Processing...';
            }
            try {
                const request = {
                    customerId: 1, // Get from session
                    hotelId: 1, // Get from session
                    orderType: orderTypeEl.value,
                    specialInstructions: ((_a = document.getElementById('specialInstructions')) === null || _a === void 0 ? void 0 : _a.value) || '',
                    discountAmount: 0,
                    createdBy: 1, // Get from session
                    orderItems: this.cart.map(item => ({
                        menuItemId: item.menuItemId,
                        quantity: item.quantity,
                        specialRequest: ''
                    }))
                };
                const response = yield orderService.createOrder(request);
                if (response.success) {
                    utils.showToast('success', 'Order created successfully!');
                    setTimeout(() => {
                        window.location.href = `/Order/Details/${response.data.orderId}`;
                    }, 1500);
                }
                else {
                    utils.showToast('error', response.message);
                    if (submitBtn) {
                        submitBtn.disabled = false;
                        submitBtn.innerHTML = 'Place Order';
                    }
                }
            }
            catch (error) {
                utils.showToast('error', 'Failed to create order');
                if (submitBtn) {
                    submitBtn.disabled = false;
                    submitBtn.innerHTML = 'Place Order';
                }
            }
        });
    }
}
const orderCreatePage = new OrderCreatePage();
window.orderCreatePage = orderCreatePage;
document.addEventListener('DOMContentLoaded', () => {
    orderCreatePage.init();
});
// Show/hide room section based on order type
(_a = document.getElementById('orderType')) === null || _a === void 0 ? void 0 : _a.addEventListener('change', (event) => {
    const select = event.target;
    const roomSection = document.getElementById('roomSection');
    if (!roomSection)
        return;
    if (select.value === 'RoomService') {
        roomSection.style.display = 'block';
    }
    else {
        roomSection.style.display = 'none';
    }
});
export { orderCreatePage };
