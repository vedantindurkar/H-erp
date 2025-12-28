import { apiClient } from "./api-client.js";
import { ApiResponse } from "./types.js";



class NotificationService {
    async getMyNotifications(unreadOnly: boolean = false): Promise<ApiResponse<any[]>> {
        return apiClient.get(`/NotificationApi/GetMy?unreadOnly=${unreadOnly}`);
    }

    async getUnreadCount(): Promise<ApiResponse<{ count: number }>> {
        return apiClient.get('/NotificationApi/GetUnreadCount');
    }

    async markAsRead(notificationId: number): Promise<ApiResponse<any>> {
        return apiClient.put(`/NotificationApi/MarkAsRead/${notificationId}`, {});
    }
}

export const notificationService = new NotificationService();