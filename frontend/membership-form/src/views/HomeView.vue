<template>
  <!-- <AuthView /> -->
  <div class="form-container">
    <div class="row g-3 align-items-center" id="homePage">
      <div class="mb-3">
        <img style="height: 200%; width: 100%; object-fit: contain" src="@/assets/wai-yuen-tong-logo.png"
        alt="wai-yuen-tong-logo">
      </div>

      <div class="text-center fw-bold h1 mb-3" style="color: #F6821F;">
        位元堂會員系統
        <br/>
        Office Use
      </div>
      <div class="btn btn-outline-secondary" role="button" id="open-popup" @click="onClickIPOSSearchMember">如未能在IPOS找尋，請按此修改</div>
      <div class="btn btn-outline-success" role="button" id="open-popup" @click="onClickSearchMember">查詢已登記會員資料<br>(可用會員號碼或手提號碼搜尋)</div>
      <div class="btn btn-outline-success" role="button" id="open-popup" @click="onClickTcmSearchMember">查詢星科病人(未登記會員資料)</div>
      <router-link class="btn btn-outline-success" role="button" :to="{ name: 'newForm' }">會員申請</router-link>
      <router-link class="btn btn-outline-success" role="button" :to="{ name: 'newMemberHistory' }">查看會員申請紀錄</router-link>

      <!-- <SearchMemberPopup ref="searchMemberPopup"></SearchMemberPopup> -->
      <SearchMemberPopupCustomDialog ref="searchMemberPopup"></SearchMemberPopupCustomDialog>
      <TcmSearchMemberPopupCustomDialog ref="tcmSearchMemberPopup"></TcmSearchMemberPopupCustomDialog>
      <IPOSSearchMemberPopupCustomDialog ref="iposSearchMemberPopup"></IPOSSearchMemberPopupCustomDialog>
    </div>
  </div>
</template>

<script>
// import SearchMemberPopup from '@/components/member/SearchMemberPopup.vue';
import SearchMemberPopupCustomDialog from '@/components/member/SearchMemberPopupCustomDialog.vue';
import TcmSearchMemberPopupCustomDialog from '@/components/member/TcmSearchMemberPopupCustomDialog.vue';
import IPOSSearchMemberPopupCustomDialog from '@/components/member/IPOSSearchMemberPopupCustomDialog.vue';
// import AuthView from '@/views/AuthView.vue';

export default {
  components: {
    // SearchMemberPopup,
    SearchMemberPopupCustomDialog,
    TcmSearchMemberPopupCustomDialog,
    IPOSSearchMemberPopupCustomDialog
    // AuthView
  },
  mounted() {

  },
  methods: {
    onClickSearchMember() {
      this.$refs.searchMemberPopup.openDialog();
    },
    onClickTcmSearchMember() {
      this.$refs.tcmSearchMemberPopup.openDialog();
    },
    onClickIPOSSearchMember() {
      this.$refs.iposSearchMemberPopup.openDialog();
    },
  },
}
</script>
<style scoped>
.form-container {
  background-color: white;
  padding: 50px;
  border-radius: 10px;
  box-shadow: 0 0 10px rgba(0, 0, 0, 0.1);
  max-width: 500px;
  margin: 0 auto;
}

.popup-overlay {
  display: none;
  position: fixed;
  z-index: 1;
  left: 0;
  top: 0;
  width: 100%;
  height: 100%;
  overflow: auto;
  background-color: rgba(0, 0, 0, 0.4);
}

.popup-content {
  background-color: #fefefe;
  margin: 15% auto;
  padding: 20px;
  border: 1px solid #888;
  /* width: 60%; */
  width: 90%;
}

.modal {
  display: none;
  position: fixed;
  z-index: 1;
  left: 0;
  top: 0;
  width: 100%;
  height: 100%;
  overflow: auto;
  background-color: rgba(0, 0, 0, 0.4);
}

.modal-content {
  background-color: #fefefe;
  margin: 15% auto;
  padding: 20px;
  border: 1px solid #888;
  width: 30%;
}
</style>