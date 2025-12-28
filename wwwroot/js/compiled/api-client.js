var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
class ApiClient {
    constructor() {
        this.baseUrl = '/api';
    }
    request(url_1) {
        return __awaiter(this, arguments, void 0, function* (url, method = 'GET', data) {
            const options = {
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
                const response = yield fetch(`${this.baseUrl}${url}`, options);
                if (response.status === 401) {
                    window.location.href = '/Auth/Login';
                    throw new Error('Unauthorized');
                }
                const result = yield response.json();
                return result;
            }
            catch (error) {
                console.error('API Error:', error);
                throw error;
            }
        });
    }
    get(url) {
        return __awaiter(this, void 0, void 0, function* () {
            return this.request(url, 'GET');
        });
    }
    post(url, data) {
        return __awaiter(this, void 0, void 0, function* () {
            return this.request(url, 'POST', data);
        });
    }
    put(url, data) {
        return __awaiter(this, void 0, void 0, function* () {
            return this.request(url, 'PUT', data);
        });
    }
    delete(url) {
        return __awaiter(this, void 0, void 0, function* () {
            return this.request(url, 'DELETE');
        });
    }
}
export const apiClient = new ApiClient();
