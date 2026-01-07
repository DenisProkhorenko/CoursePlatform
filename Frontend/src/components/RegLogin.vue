<script setup>
import RegisterModal from "@/components/RegisterModal.vue";
import LoginModal from "@/components/LoginModal.vue";
import {ref} from "vue";

const showLoginModal = ref(false)
const showRegisterModal = ref(false)

async function openRegister() {
  showRegisterModal.value = true;
}

async function openLogin() {
  showLoginModal.value = true
}
</script>

<template>
  <div class="buttons">
    <button class="register" @click="openRegister()">Register</button>
    <button class="login" @click="openLogin()">Log in</button>
  </div>

  <Teleport to="body">
    <RegisterModal :show="showRegisterModal" @close="showRegisterModal = false">
    </RegisterModal>
  </Teleport>

  <Teleport to="body">
    <LoginModal :show="showLoginModal" @close="showLoginModal = false">
    </LoginModal>
  </Teleport>
</template>

<style scoped>

.buttons > button{
  width: fit-content;
  background: white;
  border: 2px solid black;
  border-radius: 5px;
  font-weight: 700;
}

.buttons{
  width: fit-content;
  height: 40px;
  display: flex;
  gap: 10px;
}

</style>