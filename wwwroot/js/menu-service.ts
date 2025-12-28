import { apiClient } from "./api-client.js";
import { ApiResponse, MenuItem } from "./types.js";  




class MenuService {
    async getAllMenuItems(): Promise<ApiResponse<MenuItem[]>> {
        return apiClient.get('/MenuItemApi/GetAll');
    }

    async getMenuItemsByHotel(hotelId: number): Promise<ApiResponse<MenuItem[]>> {
        return apiClient.get(`/MenuItemApi/GetByHotel/${hotelId}`);
    }

    async getMenuItemById(menuItemId: number): Promise<ApiResponse<MenuItem>> {
        return apiClient.get(`/MenuItemApi/GetById/${menuItemId}`);
    }
}

export const menuService = new MenuService();