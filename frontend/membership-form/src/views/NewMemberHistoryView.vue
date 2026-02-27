<template>
  <div class="form-container">
    <div class="mb-3">
      <img src="@/assets/wai-yuen-tong-logo.png" alt="wai-yuen-tong-logo" class="wyt-logo" width="80">
    </div>

    <h1 class="fw-bold">最近會員申請紀錄</h1>
    <div>
      以下是儲存在此裝置上的最近會員申請紀錄。
    </div>
    <div>
      <table class="table table-bordered table-warning">
        <thead class="table-primary">
          <tr>
            <th>日期</th>
            <th>中文姓名</th>
            <th>電話</th>
            <th>登記訊息</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="rec in records" :key="rec.id">
            <td>{{ rec.createdDate }}</td>
            <!-- <td>{{ rec.cname }}</td> -->
            <td>{{ rec.chineseName }}</td>
            <!-- <td>{{ rec.prefix_mobile + ' ' + rec.tel_mobile }}</td> -->
            <td>{{ rec.phone }}</td>
            <td>{{ rec.msg }}</td>
          </tr>
        </tbody>
      </table>
    </div>

    <div>
      <router-link :to="{ name: 'home' }" class="btn btn-secondary w-100" role="button">返回</router-link>
    </div>
  </div>
</template>
<script>
export default {
  data() {
    return {
      records: [],
    }
  },
  mounted() {
    this.getMemberRecordsFromLocalStorage();
  },
  methods: {
    getMemberRecordsFromLocalStorage() {
      const key = process.env.VUE_APP_LOCALSTORAGE_KEY_NEW_MEMBERS;
      const dataStr = localStorage.getItem(key);
      let data = [];
      if (dataStr) {
        try {
          data = JSON.parse(dataStr);
        } catch (e) {
          console.log('Cannot parse localstorage data');
          console.log(e);
          data = [];
        }
      }
      this.records = data.slice();
    },
  }
}
</script>
<style scoped>
.form-container {
  background-color: white;
  padding: 20px;
  border-radius: 5px;
  box-shadow: 0 0 10px rgba(0, 0, 0, 0.1);
  max-width: 800px;
  margin: 0 auto;
}
</style>