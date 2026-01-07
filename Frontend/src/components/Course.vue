<script setup>
import {ref, computed} from "vue";
import { jwtDecode } from 'jwt-decode';
import DetailedCourseModal from '@/components/DetailedCoursModal.vue'
import {userData, syncAuth} from '/src/auth.js';
import { port } from "@/config.js";

const props = defineProps({
  course: {
    type: Object,
    required: true
  },
  showAdd : {
    type : Boolean,
    required: true
  },
})
const showModal = ref(false)

const courseId = computed(() => props.course.id)
const token = localStorage.getItem('authToken');
function openCourse() {
  showModal.value = true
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
</script>

<template>

  <div class="course">
      <h1>{{course.title }}</h1>
      <p>{{course.description}}</p>
    <div class="hoursButtons">
      <h2>{{course.numberOfHours}}</h2>
      <button type="submit" v-if="props.showAdd" @click="ShowPopup()">Add</button>
      <button @click="openCourse()">Explore</button>
    </div>
  </div>

  <Teleport to="body">
      <DetailedCourseModal :show="showModal"  :course-id="courseId" :show-add="false" @close="showModal = false">
      </DetailedCourseModal>
  </Teleport>

</template>

<style scoped>
  .course{
    color: #111111;
    flex: 0 1 250px;
    height: 100%;
    border: 1px solid #ddd;
    padding: 16px;
    border-radius: 8px;
    background: white;
  }

  h1 {
    font-size: 14px;
    min-height: 25%;
    font-weight: 700;
    text-align: center;
    padding-bottom: 5px;
  }

  p{
    font-size: 16px;
    text-align: center;
    min-height: 60%;
    padding-bottom: 15px;
  }

  .hoursButtons{
    display: flex;
    flex-direction: row;
    gap: 25px;
  }

  .hoursButtons > h2 {
    width: 20%;
    font-weight: 700;
  }

  .hoursButtons > button{
    width: 40%;
    background: white;
    border: 2px solid black;
    border-radius: 5px;
    font-weight: 700;
  }
</style>