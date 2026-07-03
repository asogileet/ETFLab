<template>
  <main class="page auth-page">
    <section class="card auth-card">
      <h1>ETF Lab</h1>
      <p class="subtitle">登入後執行 0050 與 00631L 回測</p>

      <label>
        <span>帳號</span>
        <input v-model="username" placeholder="admin" />
      </label>

      <label>
        <span>密碼</span>
        <input v-model="password" type="password" placeholder="1234" />
      </label>

      <button :disabled="loading" @click="handleLogin">
        {{ loading ? "登入中..." : "Login" }}
      </button>

      <p v-if="error" class="error">{{ error }}</p>
    </section>
  </main>
</template>

<script setup>
import { ref } from "vue";
import { useRouter } from "vue-router";
import { login } from "../api/etf";

const router = useRouter();
const username = ref("admin");
const password = ref("1234");
const loading = ref(false);
const error = ref("");

async function handleLogin() {
  loading.value = true;
  error.value = "";

  try {
    const res = await login(username.value, password.value);
    localStorage.setItem("token", res.token);
    localStorage.setItem("userId", res.userId);
    router.push("/dashboard");
  } catch (e) {
    error.value = e.message;
  } finally {
    loading.value = false;
  }
}
</script>
