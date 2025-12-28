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
class NotificationService {
    getMyNotifications() {
        return __awaiter(this, arguments, void 0, function* (unreadOnly = false) {
            return apiClient.get(`/NotificationApi/GetMy?unreadOnly=${unreadOnly}`);
        });
    }
    getUnreadCount() {
        return __awaiter(this, void 0, void 0, function* () {
            return apiClient.get('/NotificationApi/GetUnreadCount');
        });
    }
    markAsRead(notificationId) {
        return __awaiter(this, void 0, void 0, function* () {
            return apiClient.put(`/NotificationApi/MarkAsRead/${notificationId}`, {});
        });
    }
}
export const notificationService = new NotificationService();
