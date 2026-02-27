<template>
  <div v-if="showAuthMessage" class="auth-overlay">
    <div class="auth-message">
      <h3>🔐 Windows 驗證 required</h3>
      <p>網域: WYT</p>
      <p>請輸入您的 Windows 帳戶密碼</p>
      <button @click="triggerAuth">手動觸發驗證</button>
    </div>
  </div>
</template>

<script>
import { authService } from '@/services/auth';

export default {
  methods: {
    async triggerAuth() {
      try {
        await authService.checkAuth();
        this.showAuthMessage = false;
      } catch (error) {
        console.log('Authentication required');
      }
    }
  }
}
</script>