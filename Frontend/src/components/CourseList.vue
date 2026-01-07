<script setup>
import Course from "@/components/Course.vue";
import { ref , computed } from 'vue'

const props = defineProps({
  courses: {
    type: Array,
    required: true
  },showAdd : {
    type : Boolean,
    required: true
  }
})

const currentPage = ref(1)
const pageSize = 3

const totalPages = computed(() =>
    Math.ceil(props.courses.length / pageSize)
)

const paginatedCourses = computed(() => {
  const start = (currentPage.value - 1) * pageSize
  return props.courses.slice(start, start + pageSize)
})

</script>

<template>
  <h1 class="title">Course List</h1>
  <div class="wrapper">
    <Course
        v-for="course in paginatedCourses"
        :key="course.id"
        :course="course"
        :show-add="props.showAdd" />
  </div>
  <div class="pagination">
    <button
        :disabled="currentPage === 1"
        @click="currentPage--"
    >
      <
    </button>

    <span>Page {{ currentPage }} of {{ totalPages }}</span>

    <button
        :disabled="currentPage === totalPages"
        @click="currentPage++"
    >
      >
    </button>
  </div>
</template>

<style scoped>



.wrapper {
  width: 100%;
  height: 100%;
  background-color: white;
  display: flex;
  flex-wrap: wrap;
  justify-content: center;
  gap: 16px;
  padding: 5px;
}

.title {
  color: #111111;
  font-weight: 700;
  padding: 10px;
  text-align: center;
}

.pagination {
  margin-top: 24px;
  display: flex;
  color: black;
  justify-content: center;
  padding-bottom: 10px;
  gap: 12px;
}

.pagination > span {
  text-align: center;
  font-weight: 700;
}

.pagination > button{
  width: 40px;
  height: 40px;
  background: white;

  border-radius: 5px;
  font-weight: 700;
}

</style>