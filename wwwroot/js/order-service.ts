import { apiClient } from "./api-client.js";
import { CreateOrderRequest, ApiResponse, Order} from "./types.js"

class OrderService {
    async createOrder(request: CreateOrderRequest): Promise<ApiResponse<any>> {
        return apiClient.post('/OrderApi/Create', request);
    }

    async getOrderById(orderId: number): Promise<ApiResponse<Order>> {
        return apiClient.get(`/OrderApi/GetById/${orderId}`);
    }

    async getOrdersByCustomer(customerId: number): Promise<ApiResponse<Order[]>> {
        return apiClient.get(`/OrderApi/GetByCustomer/${customerId}`);
    }

    async getOrdersByHotel(hotelId: number, status?: string): Promise<ApiResponse<Order[]>> {
        const url = status
            ? `/OrderApi/GetByHotel/${hotelId}?status=${status}`
            : `/OrderApi/GetByHotel/${hotelId}`;
        return apiClient.get(url);
    }

    async updateStatus(orderId: number, status: string): Promise<ApiResponse<any>> {
        return apiClient.put('/OrderApi/UpdateStatus', { orderId, status });
    }

    async cancelOrder(orderId: number, reason: string): Promise<ApiResponse<any>> {
        return apiClient.delete(`/OrderApi/Cancel/${orderId}`);
    }
}

export const orderService = new OrderService();