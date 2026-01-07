<script setup>

import Lesson from "@/components/Lesson.vue";

const props = defineProps({
  lessons:{
    type : Array,
    required: true,
    default: () => []
  }
})

</script>

<template>
  <div class="wrapper">
    <h1 class="title">Lesson List</h1>
    <div class="lesson-wrapper">
      <Lesson
          v-for="lesson in props.lessons"
          :lesson="lesson"
      />

      <Lesson
          v-for="lesson in props.lessons"
          :lesson="lesson"
      />
      <Lesson
          v-for="lesson in props.lessons"
          :lesson="lesson"
      />
      <Lesson
          v-for="lesson in props.lessons"
          :lesson="lesson"
      />

    </div>
  </div>

</template>

<style scoped>

.wrapper {
  width: 100%;
  height: fit-content;
  background-color: white;
  display: flex;
  flex-direction: column;
}

.lesson-wrapper{
  height: 300px;
  overflow-y: scroll;
  display: flex;
  flex-direction: column;
  gap: 5px;
}

.title {
  color: #111111;
  font-weight: 700;
  font-size: 20px;
}

</style>