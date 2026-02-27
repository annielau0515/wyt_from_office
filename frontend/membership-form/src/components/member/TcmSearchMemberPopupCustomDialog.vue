<template>
  <CustomDialog ref="dialog">

    <div class="dialog-container">
      <div class="dialog-top">
        <div class="d-flex justify-content-between">
          <h3 class="fw-bold text-wyt">星科病人資料搜尋</h3>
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
                  v-model.trim="searchParam.ContactTel">
              </div>
              <!-- <div class="form-group col-6 mb-2">
                <label for="i_tel_mobile" class="fw-bold">聯絡電話(住宅)</label>
                <input type="text" inputmode="tel" class="form-control" id="i_tel_mobile"
                  v-model.trim="searchParam.tel_home">
              </div> -->
              <div class="form-group col-6 mb-2">
                <label for="i_mem_no" class="fw-bold">病人編號</label>
                <input type="text" class="form-control" id="i_mem_no" v-model.trim="searchParam.CustomerID">
              </div>
              <div class="form-group col-6 mb-2">
                <label for="i_cname" class="fw-bold">中文姓名</label>
                <input type="text" class="form-control" id="i_cname" v-model.trim="searchParam.ChineseName">
              </div>
              <div class="form-group col-6 mb-2">
                <label for="i_cname" class="fw-bold">身份證號碼</label>
                <input type="text" class="form-control" id="i_hkid" v-model.trim="searchParam.IDNo">
              </div>
            </div>


            <div>
              <button type="submit" class="btn btn-success me-2" :disabled="isDisableSearch">搜尋</button>
              <button type="button" class="btn btn-secondary me-2" @click="reset_searchParam">重設</button>
            </div>
          </div>

        </form>

        <div class="mb-3">
          {{ msg }}
        </div>

        <div v-show="!isLoading && searchResult.length !== 0">
          <table class="table table-bordered">
            <thead class="table-light">
              <tr>
                <th>病人編號</th>
                <th>登記店鋪</th>
                <th>中文姓名</th>
                <th>聯絡電話(手提)</th>
                <th>登記日期</th>
                <th>狀態</th>
                <th>操作</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="r in searchResult" :key="r.id" class="result-tr">
                <td>{{ r.CustomerID }}</td>
                <td>{{ r.Warehouse || '' }}</td>
                <td>{{ r.ChineseName || '' }}</td>
                <td>{{ r.ContactTel || '' }}</td>
                <td>{{ r.RegisterDate?.substring(0, 11).replace('T', ' ') || '' }}</td>
                <td>{{ r.Status == '100' ? '生效' : '停用' || '' }}</td>
                <td>
                  <button type="button" class="btn btn-primary edit-btn" :id="`editBtn_${r.CustomerID}`"
                    @click="$router.push({ name: 'newTcmForm', query: { CustomerID: r.CustomerID } })">創建會員</button>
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
import MemberSearchParam from '@/models/TcmSearchParam';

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
      return (this.searchParam.ChineseName === '' && this.searchParam.CustomerID === '' && this.searchParam.ContactTel === '' && this.searchParam.IDNo === '')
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
          ContactTel: this.searchParam.ContactTel,
          CustomerID: this.searchParam.CustomerID,
          ChineseName: this.searchParam.ChineseName,
          IDNo: this.searchParam.IDNo
        };
        Object.keys(params).forEach(key => {
          if (params[key] === '') {
            delete params[key];
          }
        });
        const response = await axiosClient.get('Contact/TcmSearch', { params });
        this.isLoading = false;
        this.searchResult = response.data;
        this.msg = this.searchResult.length === 0 ? '沒有找到資料，請開設會員。' : '';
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
</style>