var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
import { apiClient } from "./api-client.js";
class OrderService {
    createOrder(request) {
        return __awaiter(this, void 0, void 0, function* () {
            return apiClient.post('/OrderApi/Create', request);
        });
    }
    getOrderById(orderId) {
        return __awaiter(this, void 0, void 0, function* () {
            return apiClient.get(`/OrderApi/GetById/${orderId}`);
        });
    }
    getOrdersByCustomer(customerId) {
        return __awaiter(this, void 0, void 0, function* () {
            return apiClient.get(`/OrderApi/GetByCustomer/${customerId}`);
        });
    }
    getOrdersByHotel(hotelId, status) {
        return __awaiter(this, void 0, void 0, function* () {
            const url = status
                ? `/OrderApi/GetByHotel/${hotelId}?status=${status}`
                : `/OrderApi/GetByHotel/${hotelId}`;
            return apiClient.get(url);
        });
    }
    updateStatus(orderId, status) {
        return __awaiter(this, void 0, void 0, function* () {
            return apiClient.put('/OrderApi/UpdateStatus', { orderId, status });
        });
    }
    cancelOrder(orderId, reason) {
        return __awaiter(this, void 0, void 0, function* () {
            return apiClient.delete(`/OrderApi/Cancel/${orderId}`);
        });
    }
}
export const orderService = new OrderService();
