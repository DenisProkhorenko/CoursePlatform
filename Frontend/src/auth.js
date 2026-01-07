// src/utils/auth.js
import { ref } from 'vue';
import { jwtDecode } from 'jwt-decode';

export const userData = ref(null);
export const isLogedIn = ref(!!localStorage.getItem('authToken'))


export const syncAuth = () => {
    const token = localStorage.getItem('authToken')
    isLogedIn.value = !!token

    if (token) {
        try {
            const decoded = jwtDecode(token)
            userData.value = {
                email: decoded["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress"],
                role: decoded["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"]
            }
        } catch (e) {
            userData.value = null
        }
    } else {
        userData.value = null
    }
}

syncAuth()