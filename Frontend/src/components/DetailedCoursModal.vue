<script setup>
import {computed, ref, watch} from 'vue'
import LessonList from "@/components/LessonList.vue";
import {syncAuth, userData} from "@/auth.js";
import { port } from "@/config.js";
const props = defineProps({
  show: Boolean,
  courseId: {
    type :String,
    required: true,
  },showAdd : {
    type : Boolean,
    required: true
  }
})

const token = localStorage.getItem('authToken');
const courseId = computed(() => props.courseId)
const course = ref(null)
const lessons = ref([])

const loadCourse = async () => {
  if (!props.courseId) return

  try {
    const res = await fetch(`http://localhost:${port}/api/Course/${props.courseId}`)
    const data = await res.json()
    course.value = data
    lessons.value = data.lessons ?? []
  } catch (err) {
    console.error(err)
  }
}


async function ShowPopup() {
  syncAuth()
  if (userData.value?.role === 'author') {
    alert("Author can not enroll into courses");
  } else if (userData.value?.role === 'student') {

    const res = await fetch(`http://localhost:${port}/api/Auth/StudentAdd`, {
      method: 'POST',
      headers: {'Content-Type': 'application/json', Authorization: `Bearer ${token}`},
      body: JSON.stringify({courseId: courseId.value, enrollmentDate: new Date(), grade: null})
    })
    if (!res.ok) {
      const errorMessage = await res.text();
      alert(`${errorMessage}`);
    }else {
      alert("Course Was added to your passing courses.")
    }

  } else {
    alert("Authorise first.")
  }
}

console.log(course.value)
watch(
    () => props.show,
    (isOpen) => {
      if (isOpen) {
        loadCourse()
      }
    }
)
</script>

<template>
  <Transition name="modal">
    <div v-if="show" class="modal-mask">
      <div class="modal-container">
        <div class="modal-header">
          <div class="modal-header__title">
            <h1>{{course.title }}</h1>
            <p>{{course.description}}</p>
          </div>
          <div class="hoursButtons">
            <h2>{{course.numberOfHours}}</h2>
          </div>
        </div>

        <div class="modal-body">
          <LessonList v-if="lessons.length" :lessons="lessons"></LessonList>
        </div>

        <div class="modal-footer">
            <button type="submit" v-if="showAdd" @click="ShowPopup()">Add</button>
            <button
                class="modal-default-button"
                @click="$emit('close')"
            >Close</button>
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
</style>
