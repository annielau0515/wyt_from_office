<template>
  <dialog ref="dialog">
    <div class="text-end">
      <button type="button" class="btn btn-danger" @click="closeDialog">X 關閉</button>
    </div>
    <form @submit="searchMember" class="mb-3">
      <h2>請輸入客戶電話號碼:</h2>
      <div class="col-auto mb-2">
        <label for="inputSearchPhone" class="form-label">聯絡電話</label>
        <div class="col-sm-10">
          <input type="tel" inputmode="tel" class="form-control" id="inputSearchPhone" placeholder="電話號碼"
            v-model.trim="searchParam.tel_mobile" ref="inputSearchPhone">
        </div>
      </div>
      <div>
        <button type="submit" class="btn btn-outline-success" :disabled="isDisableSearch">搜尋</button>
      </div>
    </form>

    <div class="mb-3" :class="{'no-data-message': searchResult.length === 0 && msg}">
      {{ msg }}
    </div>

    <div v-show="!isLoading && searchResult.length !== 0">
      <table class="table table-bordered">
        <thead class="table-light">
          <tr>
            <th>會員號碼</th>
            <th>簽發地點</th>
            <th>中文姓名</th>
            <th>聯絡電話(手提)</th>
            <th>入會日期</th>
            <th>狀態</th>
            <th>操作</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="r in searchResult" :key="r.id" class="result-tr">
            <td>{{ r.mem_no }}</td>
            <td>{{ r.crt_shopid || '' }}</td>
            <td>{{ r.cname || '' }}</td>
            <td>{{ r.tel_mobile || '' }}</td>
            <td>{{ r.join_date?.substring(0, 16).replace('T', ' ') || '' }}</td>
            <td>{{ r.memStatusId === "1" ? '生效' : '已停用' }}</td>
            <td>
              <button type="button" class="btn btn-primary edit-btn" :id="`editBtn_${r.mem_no}`"
                @click="$router.push({ name: 'updateForm', query: { mem_no: r.mem_no } })">修改資料</button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </dialog>
</template>
<script>
import axiosClient from '@/router/axios';

export default {
  data() {
    return {
      searchParam: {
        tel_mobile: '',
      },
      searchResult: [],

      msg: '',
      isLoading: false,
    }
  },
  computed: {
    isDisableSearch() {
      return this.searchParam.tel_mobile === '' || this.isLoading;
    },
  },
  methods: {
    openDialog() {
      this.$refs.dialog.showModal();
      this.$refs.dialog.scrollTop = 0;
    },
    closeDialog() {
      this.$refs.dialog.close();
    },
    async searchMember(e) {
      e.preventDefault();
      this.isLoading = true;
      try {
        this.msg = '搜尋中...';
        const response = await axiosClient.post('Member/Search', this.searchParam);
        this.isLoading = false;
        this.searchResult = response.data;
        this.msg = this.searchResult.length === 0 ? '沒有找到資料，請到「會員申請」開設會員。' : '';
        console.log(JSON.parse(JSON.stringify(this.searchResult)));
      } catch (e) {
        console.log(e);
        this.isLoading = false;
        this.msg = "無法搜尋。錯誤訊息：" + JSON.stringify(e?.message);
      }
    },
  },
}
</script>
<style scoped>
dialog {
  width: 90%;
  height: 90%;
  border: none;
  padding: 20px;
}

tr:hover {
  background-color: yellow;
}

/* 添加消息样式 */
.message-container {
  font-size: 16px;
  font-weight: bold;
  color: #d9534f; /* 红色，表示警告/提示信息 */
  padding: 8px 12px;
  border-radius: 4px;
  background-color: #f8f9fa;
  border-left: 4px solid #d9534f;
}

/* 或者使用类名来区分不同类型的消息 */
.no-data-message {
  font-size: 52px;
  font-weight: bold;
  color: #d9534f;
  padding: 8px 12px;
  border-radius: 4px;
  background-color: #f8f9fa;
  border-left: 4px solid #d9534f;
}
</style>