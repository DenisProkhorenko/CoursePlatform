<script setup>
import FooterContent from '@/components/FooterContent.vue'

import  axios  from 'axios'
import { ref, onMounted , computed} from 'vue'
import CourseList from "@/components/CourseList.vue";
import RegLogin from "@/components/RegLogin.vue";
import {isLogedIn, syncAuth, userData} from "@/auth.js";
import {port} from "@/config.js";
import DetailedCourseModal from "@/components/DetailedCoursModal.vue";
import StudentCoursesModal from "@/components/StudentCoursesModal.vue";
import AuthorCoursesModal from "@/components/AuthorCoursesModal.vue";


const courses = ref([])
const CourseName = ref('')


async function fetchCourses() {
  try {
    const res = await fetch(`http://localhost:${port}/api/Course/search?title=${encodeURIComponent(CourseName.value)}`)

    if(!res){
      return
    }
    courses.value = await res.json()
  } catch (err) {
    console.error('Failed to fetch courses:', err)
    courses.value = []
  }
}

const showStudentModal = ref(false)
const showAuthorModal = ref(false)
syncAuth()

function seePassingCourses() {
  console.log(userData.value.role)
  if(userData.value?.role == 'student') {
    console.log(1)
    showStudentModal.value = true
  }else if(userData.value?.role == 'author') {
    console.log(2)
    showAuthorModal.value = true
  }

}

onMounted(async () => {
  const response = await axios.get(`http://localhost:${port}/api/Course`)
  console.log(response)
  courses.value = response.data
  console.log(courses.value)
  syncAuth()
})


function logOut() {
  localStorage.removeItem('authToken');
  syncAuth()
}
function search(){
  fetchCourses()
}

</script>

<template>
  <!DOCTYPE html>
  <html lang="en">
  <head>
    <meta charset="UTF-8" />
    <title>Header Layout</title>
  </head>
  <body>
    <div class="page_wrapper">
      <header>
        <div class="headerWrapper">
          <div class="main-bar">
            <div class="main-bar-ico">
              <div class="icon">
                <button class="icon" @click="search">
                  <img class="loop" src="./assets/loop.png" alt="">
                </button>
              </div>
              <input
                  type="text"
                  placeholder="Search..."
                  class="search-input"
                  v-model="CourseName"
                  @keyup.enter="search"
              />>
            </div>
          </div>
          <div class="side-box">
            <div class="side">
              <button class="log_out" v-if="isLogedIn" @click="logOut()">Log out</button>
              <RegLogin v-else>

              </RegLogin>
              <button class="icon2" @click="seePassingCourses()">
                <img src="./assets/user.png" alt="">
              </button>
            </div>
          </div>
        </div>
      </header>
      <main>
        <div class="main-wrapper">
          <div class="main-content">
            <CourseList :courses="courses" :show-add="true" />
          </div>
        </div>
      </main>
      <footer>
        <FooterContent>

        </FooterContent>
      </footer>
    </div>
  </body>
  </html>

  <Teleport to="body">
    <StudentCoursesModal :show="showStudentModal" :course-id="courseId" @close="showStudentModal = false">
    </StudentCoursesModal>
  </Teleport>
  <Teleport to="body">
    <AuthorCoursesModal :show="showAuthorModal" :course-id="courseId" @close="showAuthorModal = false">
    </AuthorCoursesModal>
  </Teleport>
</template>

<style scoped>


.headerWrapper {
  width: 100%;
  height: 60px;
  border: 2px solid gray;
  background-color: white;
  border-radius: 20px;
  display: flex;
  padding: 5px;
  align-items: center;
  gap: 20px;
}
.log_out{
  width: fit-content;
  height: 40px;
  background: white;
  border: 2px solid black;
  border-radius: 5px;
  font-weight: 700;
}
.main-bar {
  width: 90%;
  height: 100%;
}

.icon2{
  background-color: white;
  border:none;
}

.side-box {
  width: 40%;
  height: 100%;

}

.main-bar-ico{
  height: 100%;
  display: flex;
  align-items: center;
  align-content: center;
  gap: 10px;
}

.loop{
  width: 25px;
  height: 25px;
}


.search-input {
  flex: 1;
  border: none;
  outline: none;
  font-size: 15px;
  color: #111;
  background: transparent;
  height: 100%;
}

.icon{
  width: 32px;
  height: 32px;
  background-color: white;
  border: none;
}
a{
  width: 100%;
  height: 100%;
  display: flex;
  align-items: center;
  justify-content: center;
}

.side{
  width: 100%;
  height: 100%;
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.main-wrapper {
  width: 100%;
  height: 100%;
  border: 2px solid gray;
  background-color: white;
  border-radius: 20px;
  display: flex;
  padding: 5px;
}

.main-content{
  width: 100%;
  height: 600px;
  display: flex;
  flex-direction: column;
  align-items: center;
}


</style>
