<script setup>

const props = defineProps({
  lesson:{
    type: Object,
    required: true
  }
})
</script>

<template>
  <div class="lesson">
    <div class="modal-header__title">
      <h1>{{ lesson.title }}</h1>
      <p>{{ lesson.content }}</p>
    </div>
    <div class="hoursButtons">
      <h1>{{ lesson.durationMinutes }}</h1>
    </div>
  </div>
</template>

<style scoped>
.lesson{
  color: #111111;
  border: 1px solid #ddd;
  padding: 5px;
  border-radius: 8px;
  background: white;
  display: flex;
  flex-direction: row;
  justify-content: space-between;
  align-items: center;
}

.modal-header__title {
  width: 80%;
  padding-left: 5px;
}

.modal-header__title > p{
  text-align: start;
}
.hoursButtons{
  width: 5%;
}


h1 {
  font-size: 14px;
  min-height: 25%;
  font-weight: 700;
  padding-bottom: 5px;
}

p{
  font-size: 16px;
  text-align: center;
  min-height: 60%;
  padding-bottom: 15px;
}

</style>