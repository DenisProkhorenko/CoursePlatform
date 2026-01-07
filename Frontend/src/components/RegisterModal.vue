<script setup>
import { ref } from 'vue'
import {syncAuth} from "@/auth.js";
import {port} from "@/config.js";

const props = defineProps({
  show: Boolean
})

function closeAndReset() {
  name.value = ''
  email.value = ''
  role.value = ''
  password.value = ''


  nameErr.value = false
  emailErr.value = false
  roleErr.value = false
  passwordErr.value = false

  emit('close')

}

const emit = defineEmits(['close'])

const emailRegex = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
let passwordRegex = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@.#$!%*?&])[A-Za-z\d@.#$!%*?&]{8,15}$/;
const nameRegex = /([a-zA-Z_\s,.'-]+)/;
const isValidEmail = (email) => emailRegex.test(email);
const isValidPassword = (password) => passwordRegex.test(password);
const isValidName= (name) => nameRegex.test(name);
const name = ref('')
const email = ref('')
const role = ref('')
const password = ref('')

const nameErr = ref(false)
const emailErr = ref(false)
const roleErr = ref(false)
const passwordErr = ref(false)

  async function registerUser(){
    console.log(email.value, role.value, password.value)
    nameErr.value = !isValidName(name.value);
    emailErr.value = !isValidEmail(email.value);
    roleErr.value = role.value.length === 0;
    passwordErr.value = !isValidPassword(password.value);
    if(nameErr.value || emailErr.value || roleErr.value || passwordErr.value){
      return
    }
    const res = await fetch(`http://localhost:${port}/api/Auth/register`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ name: name.value, email: email.value, role: role.value, password: password.value })
    })

    if (res.ok) {
      const token = await res.text();
      localStorage.setItem('authToken', token);
      syncAuth()
    }

    closeAndReset()
  }
</script>

<template>
  <Transition name="modal">
    <div v-if="show" class="modal-mask">
      <div class="wrapper">
        <button class="close" @click="closeAndReset()">X</button>
        <div class="title"><span>Register Form</span></div>
        <form action="#">
          <div class="row">
            <i class="fas fa-user"></i>
            <input type="text" placeholder="Name" v-model="name" required />
          </div>
          <p class="error" v-if="nameErr">Name Cant contain digits.</p>
          <div class="row" >
            <i class="fas fa-user"></i>
            <input type="text" placeholder="Email"  v-model="email" required />
          </div>
          <p class="error" v-if="emailErr">Please enter a valid email.</p>
          <div class="row">
            <i class="fas fa-user-graduate"></i>
            <select required v-model="role">
              <option value="" disabled selected>Select role</option>
              <option value="student">Student</option>
              <option value="author">Author</option>
            </select>
          </div>
          <p class="error" v-if="roleErr">Please choose role.</p>
          <div class="row">
            <i class="fas fa-lock"></i>
            <input type="password" placeholder="Password" v-model="password" required />
          </div>
          <p class="error" v-if="passwordErr">Please enter a valid password.</p>
          <p class="error" v-if="passwordErr">at least 8 char, 1 lowercase letter, 1 uppercase error, 1 special symbol, 1 digit or more.</p>
          <div class="row button">
            <input type="submit" value="Register" @click="registerUser()" />
          </div>
        </form>
      </div>
    </div>
  </Transition>
</template>

<style scoped>

.modal-mask {
  position: fixed;
  z-index: 9998;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  background-color: rgba(0, 0, 0, 0.5);
  display: flex;
  color: #111111;
  transition: opacity 0.3s ease;
}

.error{
  font-weight: 700;
  font-size: 16px;
  color: red;
}

.close{
  left: 92%;
  background: white;
  border: none;
}

.wrapper {
  min-width: 500px;
  height: fit-content;
  margin: auto;
  max-width: 500px;
  width: 100%;
  background: #fff;
  border-radius: 5px;
  box-shadow: 0px 4px 10px 1px rgba(0, 0, 0, 0.1);
}
.wrapper .title {
  height: 120px;
  background: #16a085;
  border-radius: 5px 5px 0 0;
  color: #fff;
  font-size: 30px;
  font-weight: 600;
  display: flex;
  align-items: center;
  justify-content: center;
}
.wrapper form {
  padding: 25px 35px;
}
.wrapper form .row {
  height: 60px;
  margin-top: 15px;
  position: relative;
}
.wrapper form .row input {
  height: 100%;
  width: 100%;
  outline: none;
  padding-left: 70px;
  border-radius: 5px;
  border: 1px solid lightgrey;
  font-size: 18px;
  transition: all 0.3s ease;
}
form .row input:focus {
  border-color: #16a085;
}
form .row input::placeholder {
  color: #999;
}

.wrapper form .row input,
.wrapper form .row select {
  height: 100%;
  width: 100%;
  outline: none;
  padding-left: 70px;
  border-radius: 5px;
  border: 1px solid lightgrey;
  font-size: 18px;
  transition: all 0.3s ease;
  appearance: none;
  background: white;
}

.wrapper form .row select {
  padding-left: 70px;
  background-image: url("data:image/svg+xml;charset=UTF-8,%3csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' fill='%2316a085'%3e%3cpolygon points='12,17.414 4.293,9.707 5.707,8.293 12,14.586 18.293,8.293 19.707,9.707 '/%3e%3c/svg%3e");
  background-repeat: no-repeat;
  background-position: right 20px center;
  background-size: 16px;
}

.wrapper form .row i {
  position: absolute;
  width: 55px;
  height: 100%;
  color: #fff;
  font-size: 22px;
  background: #16a085;
  border: 1px solid #16a085;
  border-radius: 5px 0 0 5px;
  display: flex;
  align-items: center;
  justify-content: center;
}
.wrapper form .pass {
  margin-top: 12px;
}
.wrapper form .pass a {
  color: #16a085;
  font-size: 17px;
  text-decoration: none;
}
.wrapper form .pass a:hover {
  text-decoration: underline;
}
.wrapper form .button input {
  margin-top: 20px;
  color: #fff;
  font-size: 20px;
  font-weight: 500;
  padding-left: 0px;
  background: #16a085;
  border: 1px solid #16a085;
  cursor: pointer;
}
form .button input:hover {
  background: #12876f;
}
.wrapper form .signup-link {
  text-align: center;
  margin-top: 45px;
  font-size: 17px;
}
.wrapper form .signup-link a {
  color: #16a085;
  text-decoration: none;
}
form .signup-link a:hover {
  text-decoration: underline;
}

.close{
  position: relative;
  font-size: 30px;
  font-weight: 700;
}
</style>