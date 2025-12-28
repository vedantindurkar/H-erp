export interface ApiResponse<T> {
    success: boolean;
    message: string;
    data: T;
    errors?: string[];
}

export interface Order {
    orderId: number;
    orderNumber: string;
    customerId: number;
    hotelId: number;
    orderType: string;
    orderStatus: string;
    totalAmount: number;
    taxAmount: number;
    finalAmount: number;
    orderDate: string;
    orderItems: OrderItem[];
    customer: Customer;
}

export interface OrderItem {
    orderItemId: number;
    menuItemId: number;
    itemName: string;
    quantity: number;
    unitPrice: number;
    totalPrice: number;
    specialRequest?: string;
}

export interface CartItem {
    menuItemId: number;
    itemName: string;
    quantity: number;
    unitPrice: number;
    totalPrice: number;
}

export interface MenuItem {
    menuItemId: number;
    itemName: string;
    description: string;
    price: number;
    categoryId: number;
    itemType: string;
    imageUrl: string;
    isAvailable: boolean;
}

export interface Customer {
    customerId: number;
    userId: number;
    user: User;
}

export interface User {
    userId: number;
    username: string;
    email: string;
    firstName: string;
    lastName: string;
    roleName: string;
}

export interface CreateOrderRequest {
    customerId: number;
    hotelId: number;
    roomId?: number;
    orderType: string;
    specialInstructions?: string;
    discountAmount: number;
    createdBy: number;
    orderItems: {
        menuItemId: number;
        quantity: number;
        specialRequest?: string;
    }[];
}