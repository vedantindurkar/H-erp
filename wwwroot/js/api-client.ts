import { ApiResponse } from "./types.js"

class ApiClient {
    private baseUrl: string = '/api';

    private async request<T>(
        url: string,
        method: string = 'GET',
        data?: any
    ): Promise<ApiResponse<T>> {
        const options: RequestInit = {
            method,
            headers: {
                'Content-Type': 'application/json',
            },
            credentials: 'include',
        };

        if (data && (method === 'POST' || method === 'PUT')) {
            options.body = JSON.stringify(data);
        }

        try {
            const response = await fetch(`${this.baseUrl}${url}`, options);

            if (response.status === 401) {
                window.location.href = '/Auth/Login';
                throw new Error('Unauthorized');
            }

            const result = await response.json();
            return result;
        } catch (error) {
            console.error('API Error:', error);
            throw error;
        }
    }

    async get<T>(url: string): Promise<ApiResponse<T>> {
        return this.request<T>(url, 'GET');
    }

    async post<T>(url: string, data: any): Promise<ApiResponse<T>> {
        return this.request<T>(url, 'POST', data);
    }

    async put<T>(url: string, data: any): Promise<ApiResponse<T>> {
        return this.request<T>(url, 'PUT', data);
    }

    async delete<T>(url: string): Promise<ApiResponse<T>> {
        return this.request<T>(url, 'DELETE');
    }
}

export const apiClient = new ApiClient();