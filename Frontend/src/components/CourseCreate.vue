<script setup>

import {isLogedIn, syncAuth, userData} from "@/auth.js";
import {port} from "@/config.js";
import {ref} from "vue";

const props = defineProps({
  show: Boolean
})

function closeAndReset() {
  title.value = ''
  description.value = ''
  numberOfHours.value = ''


  titleErr.value = false
  descriptionErr.value = false
  numberOfHoursErr.value = false

  emit('close')

}

const emit = defineEmits(['close'])

const title = ref('')
const description = ref('')
const numberOfHours = ref('')

const titleErr = ref(false)
const descriptionErr = ref(false)
const numberOfHoursErr = ref(false)

async function createNewCourse() {
  titleErr.value = title.value.length < 2 || title.value.length > 30;
  descriptionErr.value = description.value.length < 2 || description.value.length > 60;
  numberOfHoursErr.value = numberOfHours.value < 10 || numberOfHours.value > 120;
  if (titleErr.value || descriptionErr.value || numberOfHoursErr.value){

    return
  }
  const token = localStorage.getItem('authToken');
  const response = await fetch(`http://localhost:${port}/api/Auth/AuthCreate`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      Authorization: `Bearer ${token}`
    },
    body: JSON.stringify({title: title.value, description: description.value, numberOfHours: numberOfHours.value})
  })

  if (response.ok) {
    alert("Course created successfully");
    syncAuth()
    closeAndReset()
  }
}

</script>

<template>
  <Transition name="modal">
    <div v-if="show" class="modal-mask">
      <div class="modal-container">
        <div class="modal-body">
          <div class="course-form-container">
            <h2>Create New Course</h2>
            <form>

              <div class="row">
                <label>Title</label>
                <p class="error" v-if="titleErr">Please enter a valid title < 30.</p>
                <input v-model="title" type="text" placeholder="Enter course title">


              </div>

              <div class="row">
                <label>Description</label>
                <p class="error" v-if="descriptionErr">Please enter a valid description. < 60</p>
                <textarea v-model="description" placeholder="Enter description"></textarea>

              </div>

              <div class="row">
                <label>Number of Hours (10 - 120)</label>
                <p class="error" v-if="numberOfHoursErr">Please enter a valid number Of Hourse < 120</p>
                <input v-model.number="numberOfHours" type="number">
                </div>

              <div class="row">
                <button type="button" @click="closeAndReset()" class="btn-secondary">Cancel</button>
                <button type="submit" @click="createNewCourse()">
                  Create Course
                </button>
              </div>
            </form>
          </div>
        </div>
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

.row{
  gap: 5px;
  align-items: center;
}

.row > button{
  width: 40%;
  background: white;
  border: 2px solid black;
  border-radius: 5px;
  font-weight: 700;
}

.modal-header__title{
  width: 80%;
}
.modal-header__title > h1{
  font-size:18px ;
  font-weight: bold;
}

.hoursButtons{
  width: 5%;
}

.modal-container {
  min-width: 500px;
  height: fit-content;
  margin: auto;
  padding: 20px 30px;
  background-color: #fff;
  border-radius: 2px;
  display: flex;
  flex-direction: column;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.33);
  transition: all 0.3s ease;
}

.modal-header{
  display: flex;
  flex-direction: row;
  justify-content: space-between;
  align-items: center;
}
.modal-header h3 {
  margin-top: 0;
  color: #42b983;

}

.modal-body {
  margin: 20px 0;
}



.modal-footer{
  display: flex;
  flex-direction: row;
  justify-content: space-between;
  width: 100%;
  height: 50%;
}

.modal-footer > button{
  width: 50px;
  height: 40px;
  background: white;
  border: 2px solid black;
  border-radius: 5px;
  font-weight: 700;
}

.modal-enter-from {
  opacity: 0;
}

.modal-leave-to {
  opacity: 0;
}

.modal-enter-from .modal-container,
.modal-leave-to .modal-container {
  -webkit-transform: scale(1.1);
  transform: scale(1.1);
}

course-form-container {
  padding: 20px;
  background: white;
  border-radius: 8px;
  color: #333;
}

.error {
  font-weight: 700;
  font-size: 16px;
  color: red;
}

.row {
  margin-bottom: 15px;
  display: flex;
  flex-direction: column;
}

label {
  font-weight: bold;
  margin-bottom: 5px;
}

input, textarea {
  padding: 8px;
  border: 1px solid #ccc;
  border-radius: 4px;
}

.input-error {
  border-color: #ff4d4d;
}

.error-msg {
  color: #ff4d4d;
  font-size: 0.8rem;
  margin-top: 4px;
}

.form-actions {
  display: flex;
  justify-content: flex-end;
  gap: 10px;
  margin-top: 20px;
}

.btn-primary {
  background-color: #42b983;
  color: white;
  border: none;
  padding: 10px 20px;
  border-radius: 4px;
  cursor: pointer;
}

.btn-secondary {
  background-color: #f8f9fa;
  border: 1px solid #ccc;
  padding: 10px 20px;
  border-radius: 4px;
  cursor: pointer;
}

button:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}
</style>