<template>
  <CustomDialog ref="dialog">

    <div class="dialog-container">
      <div class="dialog-top">
        <div class="d-flex justify-content-between">
          <h3 class="fw-bold text-wyt">會員資料搜尋</h3>
          <button type="button" class="btn btn-danger" @click="closeDialog">X 關閉</button>
        </div>
      </div>
      <div class="dialog-content">
        <form @submit="searchMember" class="mb-3">
          <div class="mb-1 fw-bold">
            只需要輸入以下其中一項:
          </div>
          <div class="container-fluid">
            <div class="row">
              <div class="form-group col-6 mb-2">
                <label for="i_tel_mobile" class="fw-bold">聯絡電話(手提) <span style="color:red;">*請加+852 / +853 / +86</span></label>
                <input type="text" inputmode="tel" class="form-control" id="i_tel_mobile"
                  v-model.trim="searchParam.phone">
              </div>
              <!-- <div class="form-group col-6 mb-2">
                <label for="i_tel_mobile" class="fw-bold">聯絡電話(住宅)</label>
                <input type="text" inputmode="tel" class="form-control" id="i_tel_mobile"
                  v-model.trim="searchParam.tel_home">
              </div> -->
              <div class="form-group col-6 mb-2">
                <label for="i_mem_no" class="fw-bold">會員編號</label>
                <input type="text" class="form-control" id="i_mem_no" v-model.trim="searchParam.memberNo">
              </div>
              <div class="form-group col-6 mb-2">
                <label for="i_cname" class="fw-bold">中文姓名</label>
                <input type="text" class="form-control" id="i_cname" v-model.trim="searchParam.chineseName">
              </div>
            </div>


            <div>
              <button type="submit" class="btn btn-success me-2" :disabled="isDisableSearch">搜尋</button>
              <button type="button" class="btn btn-secondary me-2" @click="reset_searchParam">重設</button>
            </div>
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
                <th style="color: gray;">舊聯絡電話</th>
                <th>聯絡電話(手提)</th>
                <th>入會日期</th>
                <th>狀態</th>
                <th>操作</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="r in searchResult" :key="r.id" class="result-tr">
                <!-- <td>{{ r.mem_no }}</td> -->
                <td>{{ r.memberNo }}</td>
                <!-- <td>{{ r.crt_shopid || '' }}</td> -->
                <td>{{ r.memCreatedShopId || '' }}</td>
                <!-- <td>{{ r.cname || '' }}</td> -->
                <td>{{ r.chineseName || '' }}</td>
                <!-- <td>{{ r.tel_mobile || '' }}</td> -->
                <td style="color: gray;">{{ r.previousPhone || '' }}</td>
                <td>{{ r.phone || '' }}</td>
                <!-- <td>{{ r.join_date?.substring(0, 16).replace('T', ' ') || '' }}</td> -->
                <td>{{ r.memJoinDate?.substring(0, 11).replace('T', ' ') || '' }}</td>
                <td>{{ r.memStatusId === "2" ? '停用' : '生效' || '' }}</td>
                <td>
                  <button type="button" :class="r.delete_flag === 1 ? 'btn btn-secondary' : 'btn btn-primary edit-btn'" :id="`editBtn_${r.phone}`"
                    @click="$router.push({ name: 'updateForm', query: { phone: r.phone } })">
                    {{ r.delete_flag === 1 ? '查看資料' : '修改資料' }}
                  </button>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </div>

  </CustomDialog>
</template>
<script>
import axiosClient from '@/router/axios';
import CustomDialog from '../common/CustomDialog.vue';
import MemberSearchParam from '@/models/memberSearchParam';

export default {
  components: {
    CustomDialog,
  },
  data() {
    return {
      searchParam: new MemberSearchParam(),
      searchResult: [],

      msg: '',
      isLoading: false,
    }
  },
  computed: {
    isDisableSearch() {
      // return (this.searchParam.tel_mobile === '' && this.searchParam.tel_home === '' && this.searchParam.mem_no === '' && this.searchParam.cname === '')
      return (this.searchParam.phone === '' && this.searchParam.memberNo === '' && this.searchParam.chineseName === '')
        || this.isLoading;
    },
  },
  methods: {
    openDialog() {
      // this.$refs.dialog.showModal();
      this.$refs.dialog.openDialog();
      // this.$refs.dialog.scrollTop = 0;
    },
    closeDialog() {
      // this.$refs.dialog.close();
      this.$refs.dialog.closeDialog();
      this.reset_searchParam();
    },
    reset_searchParam() {
      this.searchParam = new MemberSearchParam();
    },
    async searchMember(e) {
      e.preventDefault();
      this.isLoading = true;
      this.searchResult = [];
      this.msg = '';
      try {
        this.msg = '搜尋中...';
        const params = {
          phone: this.searchParam.phone,
          memberNo: this.searchParam.memberNo,
          chineseName: this.searchParam.chineseName
        };
        Object.keys(params).forEach(key => {
          if (params[key] === '') {
            delete params[key];
          }
        });
        const response = await axiosClient.get('Contact/search', { params });
        this.isLoading = false;
        this.searchResult = response.data;
        this.msg = this.searchResult.length === 0 ? '沒有找到資料，請到「會員申請」開設會員。' : '';
        console.log(JSON.parse(JSON.stringify(this.searchResult)));
      } catch (e) {
        console.log(e);
        this.isLoading = false;
        if (e.response) {
          const errorMessage = e.response.data?.message || 
                               e.response.Error || 
                               e.response.statusText ||
                               e.response.data ||
                               "請求失敗";
          this.msg = `無法搜尋。錯誤訊息：${JSON.stringify(errorMessage)}`;
        } else if (e.request) {
          this.msg = "無法連接到伺服器，請檢查網絡連接";
        } else {
          this.msg = "請求設定錯誤，請稍後再試";
        }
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

.dialog-container {
  height: 100%;
  display: flex;
  flex-direction: column;
}

/* .dialog-top {} */

.dialog-content {
  flex: 1;
  overflow-y: auto;
  padding: 10px;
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