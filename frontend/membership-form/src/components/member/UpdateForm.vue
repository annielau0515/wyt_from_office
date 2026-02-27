<template>
  <div class="form-container">
    <img src="@/assets/wai-yuen-tong-logo.png" alt="wai-yuen-tong-logo" class="wyt-logo" width="80" height="50">
    <form class="row g-3" id="update-form" @submit="submitForm">
      <h1>位元殿堂 ({{ isAccountDisabled ? '會員查看資料' : '會員更改資料' }})</h1>
      <!-- <button type="button" class="btn btn-primary" id="debugBtn">Debug</button> -->

      <div class="title-bar">
        <h1>個人資料</h1>
      </div>

      <p>附有（<span style="color:red;">*</span>）號之部份為必填項目，否則我們將不能處理閣下之申請</p>
      <p v-if="isAccountDisabled" style="font-weight: bold; font-style: italic;">此會員已轉電話號碼，無法修改資料。</p>

      <div class="col-auto">
        <label for="inputNewNumber">會員編號</label>
        <input type="text" class="form-control" id="inputNewNumber" disabled v-model="member.memberNo" >
      </div>

      <div class="col-auto">
        <label for="selectMemberType" class="">會員類別</label>
        <select class="form-select" :disabled="isAccountDisabled" id="selectMemberType" v-model="member.prefix">  <!-- :disabled="hasExistingMemberType" -->
          <option value="0">請選擇</option>
          <option v-for="type in availableMemberTypes" :key="type.prefix || type.cname" :value="type.prefix">{{ type.prefix ? `${type.cname}(${type.prefix})` : type.cname }}</option>
        </select>
      </div>

      <div class="col-auto">
        <label for="selectMemberStatus" class="">會員狀態</label>
        <select class="form-select" id="selectMemberStatus" :disabled="isAccountDisabled" v-model="member.memStatusId">  <!-- :disabled="hasExistingMemberType" -->
          <option value="0">請選擇</option>
          <option v-for="type in availableMemberStatus" :key="type.prefix || type.cname" :value="type.prefix">{{ type.prefix ? (type.prefix === '2' ? type.cname : '生效') : type.cname }}</option>
        </select>
      </div>

      <div></div>

      <div class="col-auto">
        <label for="inputCname" class="form-label mandatory">
          <span>姓名</span>
          <span class="label-remark">需與任何身份證明文件上資料相同</span>
        </label>
        <input type="text" class="form-control" id="inputCname" :disabled="isAccountDisabled" placeholder="" v-model.trim="member.cname" ref="cname"
          @input="() => errors.cname = false">
        <div class="error" v-show="errors.cname">請輸入姓名</div>
      </div>

      <div class="col-auto">
        <label for="selectGender" class="form-label mandatory">性別</label>
        <select class="form-select" id="selectGender" v-model="member.sex_id" :disabled="isAccountDisabled" ref="sex_id"
          @change="() => errors.sex_id = false">
          <option disabled value="">選擇</option>
          <option v-for="sex in selectGenders" :key="sex.id" :value="sex.sex_id">{{ sex.sex }}</option>
        </select>
        <div class="error" v-show="errors.sex_id">請選擇性別</div>
      </div>

      <div></div>

      <div class="col-auto">
        <label for="selectMonth" class="form-label mandatory">
          <span>出生月份</span>
          <span class="label-remark">需與任何身份證明文件上資料相同</span>
        </label>
        <select class="form-select" id="selectMonth" v-model="member.birth_month" :disabled="isAccountDisabled" ref="birth_month"
          @change="() => errors.birth_month = false">
          <option disabled value="">請選擇</option>
          <option v-for="i in 12" :key="i" :value="i">{{ i }}</option>
        </select>
        <div class="error" v-show="errors.birth_month">請選擇出生月份</div>
      </div>

      <div class="col-auto">
        <label for="year" class="form-label">出生年份</label>
        <input type="number" class="form-control" id="inputYear" :disabled="isAccountDisabled" v-model="member.birth_year" ref="birth_year"
          @input="() => errors.birth_year = false" @blur="onChange_birth_year">
        <div class="error" v-show="errors.birth_month">請輸入正確的出生年份</div>
      </div>

      <div class="col-auto">
        <label for="inputAge" class="form-label mandatory">年齡組別</label>
        <div class="input-group has-validation">
          <select class="form-select" id="selectAge" ref="age_range_id" :disabled="isAccountDisabled" v-model="member.age_range_id"
            @change="() => { errors.age_range_id = false; member.birth_year = '' }">
            <option disabled value="0">請選擇</option>
            <option v-for="age in selectAges" :key="age.id" :value="age.age_range_id">{{ age.age_range }}</option>
          </select>
          <span class="input-group-text" id="inputGroupPrepend">歲</span>
          <div class="error" v-show="errors.age_range_id">請選擇年齡組別</div>
        </div>
      </div>

      <div></div>

      <div class="col-sm">
        <label for="inputEmail">電郵地址</label>
        <input type="email" class="form-control" id="inputEmail" placeholder="" :disabled="isAccountDisabled" v-model.trim="member.Email" ref="email"
          @input="() => errors.email = false">
        <div class="error" v-show="errors.email">請輸入正確的電郵地址</div>
      </div>

      <div></div>

      <div class="col-auto">
        <label for="inputPhone" class="form-label mandatory">聯絡電話</label>
        <div class="input-group has-validation">
          <select class="form-select" id="selectCountry" disabled v-model="member.prefix_mobile" @change="onChange_prefix_mobile"
            ref="prefix_mobile">
            <option value="" disabled>請選擇</option>
            <option value="852" selected>香港+852</option>
            <option value="853">澳門+853</option>
            <option value="86">中國+86</option>
            <option value="1">加拿大+1</option>
            <option value="1">美國+1</option>
            <option value="44">英國+44</option>
            <option value="61">澳洲+61</option>
            <option value="60">馬來西亞+60</option>
            <option value="63">菲律賓+63</option>
            <option value="65">新加坡+65</option>
            <option value="886">台灣+886</option>
            <option value="84">越南+84</option>
            <option value="0000">其他</option>
          </select>
           <!-- <span class="input-group-text">{{ formattedCountryCode }}</span> -->
          <input disabled type="tel" inputmode="tel" class="form-control" id="inputPhone" placeholder="聯絡電話"
            :maxlength="tel_mobile_len" v-model.trim="member.tel_mobile" ref="tel_mobile"
            @input="validatePhoneNumber">
          <div class="error col-12" v-show="errors.prefix_mobile || errors.tel_mobile">請輸入聯絡電話</div>
        </div>
      </div>

      <div></div>

      <label for="inputAddress" class="fw-bold">通訊地址</label>
      <div class="col-auto">
        <label for="selectResidence" class="form-label mandatory">居住地</label>
        <select class="form-select" id="selectResidence" :disabled="isAccountDisabled" v-model="member.residence_id" @change="onChange_residence"
          ref="residence_id">
          <option selected disabled value="">請選擇</option>
          <option :value="1">香港</option>
          <option :value="6">中國內地</option>
          <option :value="5">澳門</option>
          <option :value="4">其他</option>
        </select>
        <div class="error" v-show="errors.residence_id">請選擇居住地</div>
      </div>

      <div class="col-sm">
        <label for="selectLocation" class="form-label mandatory">地區</label>
        <select class="form-select" id="selectLocation" v-model="member.location_id" @change="onChange_location"
          :disabled="selectLocations_disabled || isAccountDisabled" ref="location_id">
          <option disabled value="">請選擇</option>
          <option v-for="location in selectLocations_filter" :key="location.id" :value="location.region_id">{{
            location.region }}</option>
        </select>
        <div class="error" v-show="errors.location_id">請選擇地區</div>
      </div>

      <div class="col-sm">
        <label for="selectSite" class="form-label mandatory">分區</label>
        <select class="form-select" id="selectSite" v-model="member.region_id" :disabled="selectSites_disabled || isAccountDisabled"
          @change="() => errors.region_id = false" ref="region_id">
          <option selected disabled value="">請選擇</option>
          <option v-for="region in selectSites_filter" :key="region.id" :value="region.region_id">{{ region.region }}
          </option>
        </select>
        <div class="error" v-show="errors.region_id">請選擇分區</div>
      </div>

      <div class="form-group">
        <label for="inputAddress" class="fw-bold">地址</label>
        <input type="text" class="form-control" :disabled="isAccountDisabled" id="inputAddress" placeholder="" v-model.trim="member.address">
      </div>

      <div class="form-check">
        <input class="form-check-input" type="checkbox" :disabled="isAccountDisabled" id="flexCheckSign" v-model="member.flexCheckSign"
          ref="flexCheckSign" @click="() => errors.flexCheckSign = false">
        <label class="form-check-sign mandatory" for="flexCheckSign">
          本人簽署此申請表格以確認本人已經細閱及明白申請表格所載述的條款及私隱聲明並同意受其約束。
        </label>
        <br />
        <span class="link" id="openPopup" @click="openTNCPopup">按此查看會員使用條款</span>&nbsp;&nbsp;
        <span class="link" id="openPopup" @click="openPrivatePopup">按此查看私隱政策 </span>
        <div class="error" v-show="errors.flexCheckSign">請勾選</div>
      </div>

      <div class="form-check">
        <input class="form-check-input" type="checkbox" :disabled="isAccountDisabled" id="flexCheckMsn" 
               v-model="member.promotion_message"
               @change="handleMasterCheckboxChange"
          ref="flexCheckMsn" @click="() => errors.flexCheckMsn = false">
        <label class="form-check-msn" for="flexCheckMsn">
          本人希望接收由位元堂的關聯公司及營銷合作伙伴發放的新聞、更新和優惠等資訊，詳情載於上述個人資料收集的聲明及目的。
        </label>

        <div class="form-check form-check-inline ms-4">
          <input class="form-check-input" type="checkbox" :disabled="isAccountDisabled" id="flexCheckSMS" 
                 v-model="member.mobileSmsOptIn"
                 @change="handleSubCheckboxChange">
          <label class="form-check-label small" for="flexCheckSMS">訊息 (社交媒體通訊軟件/電話短訊)</label>
        </div>

        <div class="form-check form-check-inline ms-4">
          <input class="form-check-input" type="checkbox" :disabled="isAccountDisabled" id="flexCheckEmail" 
                 v-model="member.promotion_message_email"
                 @change="handleSubCheckboxChange">
          <label class="form-check-label small" for="flexCheckEmail">電郵</label>
        </div>

        <div class="form-check form-check-inline ms-3">
          <input class="form-check-input" type="checkbox" :disabled="isAccountDisabled" id="flexCheckCall" 
                 v-model="member.phoneCallFlag"
                 @change="handleSubCheckboxChange">
          <label class="form-check-label small" for="flexCheckCall">電話</label>
        </div>
      </div>

      <div class="col-auto">
        <label for="inputDate" class="form-label">日期</label>
        <input type="date" class="form-control" id="inputDate" v-model="currentDate" disabled />
      </div>

      <div v-if="!isAccountDisabled" class="title-bar">
        <h1>OFFICE專用</h1>
      </div>

      <div v-if="!isAccountDisabled" class="col-auto">
        <label for="inputStaffID" class="form-label mandatory">Office同事編號</label>
        <div class="input-group has-validation">
          <!-- <span class="input-group-text">WYT-</span> -->
          <select class="input-group-text" id="selectStaffPrefix" v-model="i_staff_name_prefix" @change="() => errors.staff_name = false">
            <option disabled value="">請選擇</option>
            <option v-for="prefix in staff_name_prefixs" :key="prefix" :value="prefix">{{ prefix }}</option>
          </select>
          <input type="text" inputmode="numeric" name="staffID" class="form-control" id="inputStaffID" minlength="5"
            maxlength="5" v-model="i_staff_name" ref="staff_name" @input="() => errors.staff_name = false">
        </div>
        <div class="error" v-show="errors.staff_name">請輸入Office同事編號</div>
      </div>

      <div v-if="!isAccountDisabled" class="col-auto">
        <label for="inputShopID" class="form-label mandatory">分店編號</label>
        <select class="form-select" id="selectShop" v-model="member.upd_shopid" ref="upd_shopid"
          @change="() => errors.upd_shopid = false">
          <option disabled value="">請選擇</option>
          <option v-for="shop in selectShops" :key="shop.id" :value="shop.Shopid">{{ shop.Sname }}</option>
          <option value="Office">Office</option>
        </select>
        <div class="error" v-show="errors.upd_shopid">請選擇分店編號</div>
      </div>

      <button v-if="!isAccountDisabled" class="btn btn-success" type="submit">修改</button>
      <router-link :to="{ name: 'home' }" class="btn btn-secondary" role="button">返回</router-link>

      <div id="modal" class="modal">
        <div class="modal-content">
          <!-- <span class="close-button">&times;</span> -->
          <h2>成功!</h2>
          <p>您已成功修改個人資料。</p>

          <a href="front.html" class="btn btn-outline-success" role="button">確定</a>
        </div>
      </div>
      <TNCPopupCustomDialog ref="TNCPopup"></TNCPopupCustomDialog>
      <PrivatePopupCustomDialog ref="PrivatePopup"></PrivatePopupCustomDialog>
    </form>
  </div>
</template>
<script>
import axiosClient from '@/router/axios';
// import TNCPopup from './TNCPopup.vue';
import Member from '@/models/member';
import JSAlert from 'js-alert';
import TNCPopupCustomDialog from './TNCPopupCustomDialog.vue';
import PrivatePopupCustomDialog from './PrivatePopupCustomDialog.vue';
import { SHA256, enc } from 'crypto-js';

export default {
  components: {
    // TNCPopup,
    TNCPopupCustomDialog,
    PrivatePopupCustomDialog
  },
  data() {
    return {
      // for selection
      selectGenders: [{ sex_id: 1, sex: '男' }, { sex_id: 2, sex: '女' }],   // 性別
      selectAges: [
        { age_range_id: 1, age_range: '18-28' }, 
        { age_range_id: 2, age_range: '29-38' }, 
        { age_range_id: 3, age_range: '39-48' }, 
        { age_range_id: 4, age_range: '49-58' }, 
        { age_range_id: 5, age_range: '59-68' }, 
        { age_range_id: 6, age_range: '69或以上' }
      ], // 年齡組別
      selectCountrys: [], // 聯絡電話區號
      // selectResidences: [], // 居住地
      selectLocations: [],  // 地區
      selectSites: [],  // 分區
      selectMemberTypes: [
        { cname: '一般會員', prefix: 'A' }, 
        { cname: '優越會員', prefix: 'C' }, 
        { cname: '尊貴會員', prefix: 'V' }, 
        { cname: '黑咭會員', prefix: 'T' },
        { cname: '至尊會員', prefix: 'X' },
      ], // 會員類別
      selectMemberStatus: [
        { cname: '生效', prefix: '1' }, 
        { cname: '停用', prefix: '2' }, 
      ], // 會員狀態

      selectShops: [], // 分店編號

      original_member: new Member(), // for comparison
      member: new Member(),
      currentDate: new Date().toISOString().substring(0, 10),
      tel_mobile_len: 8, // 8, 11, 15

      // 門市同事編號
      i_staff_name_prefix: 'WYT-',
      staff_name_prefixs: ['WYT-', 'MAC-'],

      // errors
      errors: {
        cname: false,
        sex_id: false,
        birth_month: false,
        birth_year: false,
        age_range_id: false,
        email: false,
        prefix_mobile: false,
        tel_mobile: false,
        residence_id: false,
        location_id: false,
        region_id: false,
        flexCheckSign: false,
        prefix: false,
        mem_id: false,
        flexCheckSell: false,
        staff_name: false,
        upd_shopid: false,
      },
    }
  },
  computed: {
    selectLocations_filter() {
      return this.selectLocations.filter(l => {
        // 香港 --> 香港, 九龍, 新界
        if (this.member.residence_id == 1 && l.region_id <= 3) {
          return true;
        }
        // 中國內地 / 澳門 / 其他 -> 其他
        else if ([4, 5, 6].includes(this.member.residence_id) && l.region_id == 4) {
          return true;
        }
        else return false;
      });
    },
    hasExistingMemberType() {
      return !!this.original_member.memberTypeDesc;
    },
    selectSites_filter() {
      return this.selectSites.filter(s => {
        // 香港 --> 香港, 九龍, 新界
        if (this.member.residence_id == 1) {
          return s.parent_region_id === this.member.location_id;
        }
        // 中國內地 / 澳門 / 其他 -> 其他
        else {
          return s.parent_region_id === this.member.residence_id;
        }
      });
    },
    selectLocations_disabled() {
      return this.selectLocations_filter.length <= 1;
    },
    selectSites_disabled() {
      return this.selectSites_filter.length <= 1;
    },
    i_staff_name: {
      get() {
        // return this.member.staff_name.replace('WYT-', '');
        return this.member.staff_name.replace(this.i_staff_name_prefix, '');
      },
      set(val) {
        // this.member.staff_name = 'WYT-' + val;
        this.member.staff_name = this.i_staff_name_prefix + val;
      }
    },
    availableMemberTypes() {
      const responseType = this.original_member.memberTypeDesc;
      const hasCustomType = responseType && !this.selectMemberTypes.some(t => t.cname === responseType);
      
      return [
        ...this.selectMemberTypes,
        ...(hasCustomType ? [{ cname: responseType, prefix: '' }] : [])
      ];
    },
    availableMemberStatus() {
      const responseType = this.original_member.memStatusId;
      const hasCustomType = responseType && !this.selectMemberStatus.some(t => t.prefix === responseType);
      
      return [
        ...this.selectMemberStatus,
        ...(hasCustomType ? [{ cname: responseType === '2' ? '停用' : '生效', prefix: responseType }] : [])
      ];
    },
    isAccountDisabled() {
      return this.member.delete_flag === 1;
    },
    mappedMemberType() {
    const originalType = this.original_member.memberTypeDesc;
    
    // Map non-standard types to standard ones
    const typeMap = {
      '手機App用戶': '一般會員',
      '92 折特選客戶': '優越會員',
      '代購客戶': '優越會員',
      '白金會員': '黑咭會員',
      '黑卡會員': '黑咭會員',
      '黃金會員': '黑咭會員'
    };
    
      return typeMap[originalType] || originalType || '一般會員';
    },
    formattedCountryCode() {
      switch (this.member.prefix_mobile) {
        case "852":
          return "香港+852";
        case "853":
          return "澳門+853";
        case "86":
          return "中國+86";
        case "1":
          return "美國+1";
        case "60":
          return "馬來西亞+60";
        case "44":
          return "英國+44";
        case "61":
          return "澳洲+61";
        case "63":
          return "菲律賓+63";
        case "65":
          return "新加坡+65";
        case "886":
          return "台灣+886";
        case "84":
          return "越南+84";
        case "0000":
          return "其他";
        default:
          return "請選擇";
      }
    },
    //
    promotion_message_sms: {
      get() {
        return this.member.promotion_message;
      },
      // no need to set at this moment
    },
    promotion_message_email: {
      get() {
        return this.member.promotion_message;
      },
      // no need to set at this moment
    },
    promotion_message_phone: {
      get() {
        return this.member.promotion_message;
      },
      // no need to set at this moment
    },
  },
  async created() {
    let phone = this.$route.query?.phone || '';
    if (phone == '') {
      await JSAlert.alert("電話號碼不正確。", "錯誤", JSAlert.Icons.Warning, "確定");
      this.$router.replace({ name: 'home' });
      return;
    }

    let loader = JSAlert.loader("請稍候...");
    // debug
    // Object.keys(this.errors).forEach(k => this.errors[k] = true);

    try {
      // 
      //this.selectGenders = await this.fetchInfo('Sex');
      //this.selectAges = await this.fetchInfo('AgeRange');
      this.selectCountrys = await this.fetchInfo('Country');
      this.selectLocations = await this.fetchInfo('Location');
      this.selectSites = await this.fetchInfo('Region');
      //this.selectMemberTypes = await this.fetchInfo('Types');
      this.selectShops = await this.fetchInfo('Shop');
      //

      // const mem_response = await axiosClient.get('Member/CustInfoByMemNo', { params: { mem_no } });
      const mem_response = await axiosClient.get('Contact/search', { params: { phone } });
      const memberData = mem_response.data[0];

      this.original_member = new Member(memberData);
      this.member = new Member(memberData);

      this.extractPrefixFromPhone(memberData.phone);

      // birth_year
      if (this.original_member.birth_year == 0) this.original_member.birth_year = null;
      if (this.member.birth_year == 0) this.member.birth_year = null;

      if (this.original_member.memberTypeDesc) {
        this.member.prefix = this.getPrefixFromTypeDesc(this.original_member.memberTypeDesc);
      }

      this.updateAddressFields(memberData.district, memberData.region);

      // this.member.promotion_message = memberData.optIn === "1";
      this.member.mobileSmsOptIn = memberData.mobileSmsOptIn === "1";
      this.member.phoneCallFlag = memberData.phoneCallFlag === "1";
      //this.member.mobileSmsOptIn = true;//memberData.mobileSmsOptIn === "1";
      //this.member.phoneCallFlag = true;//memberData.phoneCallFlag === "1";
      this.member.promotion_message_email = memberData.optIn === "1";

      this.member.promotion_message = this.member.mobileSmsOptIn || this.member.phoneCallFlag || this.member.promotion_message_email;

      // update residence_id, location_id, region_id
      let parent_region_id = this.selectSites.find(r => r.region_id == this.member.region_id)?.parent_region_id || 0;
      if ([4, 5, 6].includes(parent_region_id)) {
        this.member.residence_id = parent_region_id;
        this.member.location_id = 4;
      }
      else if ([1, 2, 3].includes(parent_region_id)) {
        this.member.residence_id = 1;
        this.member.location_id = parent_region_id;
      }

      console.log(mem_response.data);

      // load shopid if saved in localstorage
      let shopid = localStorage.getItem('vip_form_default_shopid');
      if (shopid) {
        this.member.upd_shopid = shopid;
      }

      loader.dismiss();
    } catch (e) {
      loader.dismiss();
      if (e?.response?.status === 404) {
        await JSAlert.alert("找不到會員紀錄。", "錯誤", JSAlert.Icons.Failed, "確定");
        this.$router.replace({ name: 'home' });
        return;
      }
      let msg = "無法獲取資料，請重新整理。如情況持續，請聯絡管理員。<br>錯誤訊息：<br>" + JSON.stringify(e);
      await JSAlert.alert(msg, "錯誤", JSAlert.Icons.Failed, "確定");
    }
  },
  methods: {
    async fetchInfo(route, params) {
      return (await axiosClient.get('Info/' + route, { params })).data;
    },
    openTNCPopup() {
      this.$refs.TNCPopup.openDialog();
    },
    openPrivatePopup() {
      this.$refs.PrivatePopup.openDialog();
    },
    onChange_birth_year() {
      console.log("onChange_birth_year");
      if (this.member.birth_year != '' && this.member.birth_year >= 1900) {
        const currentYear = new Date().getFullYear();
        const age = currentYear - this.member.birth_year;
        if (age >= 69) this.member.age_range_id = 6;
        else if (age >= 59) this.member.age_range_id = 5;
        else if (age >= 49) this.member.age_range_id = 4;
        else if (age >= 39) this.member.age_range_id = 3;
        else if (age >= 29) this.member.age_range_id = 2;
        else if (age >= 18) this.member.age_range_id = 1;
        else {
          this.member.age_range_id = 0;
        }
      }
      else {
        this.member.age_range_id = 0;
      }
    },
    getPrefixFromTypeDesc(typeDesc) {
      const typeMap = {
        '一般會員': 'A',
        '尊貴會員': 'V',
        '黑咭會員': 'T',
        '優越會員': 'C',
        '至尊會員': 'X',
        // Add mappings for non-standard types
        '手機App用戶': 'A',
        '92 折特選客戶': 'C',
        '代購客戶': 'C',
        '白金會員': 'T',
        '黑卡會員': 'T',
        '黃金會員': 'T'
      };
      return typeMap[typeDesc] || 'A';
    },
    validatePhoneNumber() {
      this.member.tel_mobile = this.member.tel_mobile.replace(/\D/g, '');
      this.errors.tel_mobile = false;
    },
    updateAddressFields(district, region){
      if (district === '香港' || district === '九龍' || district === '新界') {
        this.member.residence_id = 1;
      } else if (district === '澳門') {
        this.member.residence_id = 5;
      } else if (district === '中國') {
        this.member.residence_id = 6;
      } else {
        this.member.residence_id = 4;
      }

      if (district === '香港'){
        this.member.location_id = 1;
      } else if (district === '九龍') {
        this.member.location_id = 2;
      } else if (district === '新界') {
        this.member.location_id = 3;
      } else {
        this.member.location_id = 4;
      }

      const foundRegion = this.selectSites.find(r => r.region == region);
      if (foundRegion) {
        this.member.region_id = foundRegion.region_id;
      } else {
        if (this.member.residence_id === 5) {
          this.member.region_id = 77; // 澳門-其他
        } else if (this.member.residence_id === 6) {
          this.member.region_id = 78; // 中國-其他
        } else {
          this.member.region_id = 79; // 其他-其他
        }
      }
    },
    extractPhoneNumber(fullPhoneNumber) {
      if (!fullPhoneNumber) return '';
  
      const phoneStr = fullPhoneNumber.toString();
      const digitsOnly = phoneStr.replace(/\D/g, '');
      //const other = '0000';
      if (digitsOnly.startsWith('852')) {
        return digitsOnly.substring(3);
      } else if (digitsOnly.startsWith('853')) {
        return digitsOnly.substring(3);
      } else if (digitsOnly.startsWith('86')) {
        return digitsOnly.substring(2);
      } else if (digitsOnly.startsWith('1')) {
        return digitsOnly.substring(1);
      } else if (digitsOnly.startsWith('44')) {
        return digitsOnly.substring(2);
      } else if (digitsOnly.startsWith('61')) {
        return digitsOnly.substring(2);
      } else if (digitsOnly.startsWith('60')) {
        return digitsOnly.substring(2);
      } else if (digitsOnly.startsWith('63')) {
        return digitsOnly.substring(2);
      } else if (digitsOnly.startsWith('65')) {
        return digitsOnly.substring(2);
      } else if (digitsOnly.startsWith('886')) {
        return digitsOnly.substring(3);
      } else if (digitsOnly.startsWith('84')) {
        return digitsOnly.substring(2);
      } 
      return digitsOnly;
    },
    extractPrefixFromPhone(phone) {
      if (!phone) return;

      const phoneStr = phone.toString();

      if (phoneStr.startsWith('+852')) {
        this.member.prefix_mobile = '852';
      } else if (phoneStr.startsWith('+853')) {
        this.member.prefix_mobile = '853';
      } else if (phoneStr.startsWith('+86')) {
        this.member.prefix_mobile = '86';
      } else if (phoneStr.startsWith('+1')) {
        this.member.prefix_mobile = '1';
      } else if (phoneStr.startsWith('+44')) {
        this.member.prefix_mobile = '44';
      } else if (phoneStr.startsWith('+61')) {
        this.member.prefix_mobile = '61';
      } else if (phoneStr.startsWith('+60')) {
        this.member.prefix_mobile = '60';
      } else if (phoneStr.startsWith('+63')) {
        this.member.prefix_mobile = '63';
      } else if (phoneStr.startsWith('+65')) {
        this.member.prefix_mobile = '65';
      } else if (phoneStr.startsWith('+886')) {
        this.member.prefix_mobile = '886';
      } else if (phoneStr.startsWith('+84')) {
        this.member.prefix_mobile = '84';
      } else {
        this.member.prefix_mobile = '0000';
      }

      // Also extract the phone number without country code
      this.member.tel_mobile = this.extractPhoneNumber(phoneStr);
    },
    onChange_prefix_mobile() {
      this.errors.prefix_mobile = false;
      switch (this.member.prefix_mobile) {
        case "852":
          this.member.residence_id = 1;
          this.tel_mobile_len = 8;
          break;
        case "853":
          this.member.residence_id = 5;
          this.tel_mobile_len = 8;
          break;
        case "86":
          this.member.residence_id = 6;
          this.tel_mobile_len = 11;
          break;
        default:
          this.member.prefix_mobile = "0000";
          this.member.residence_id = 4;
          this.tel_mobile_len = 15;
      }
      this.validatePhoneNumber();
      this.onChange_residence();
    },
    handleMasterCheckboxChange(){
      if (this.member.promotion_message) {
        this.member.mobileSmsOptIn = true;
        this.member.promotion_message_email = true;
        this.member.phoneCallFlag = true;
      } else {
        this.member.mobileSmsOptIn = false;
        this.member.promotion_message_email = false;
        this.member.phoneCallFlag = false;
      }
    },
    handleSubCheckboxChange(){
      this.promotion_message = this.promotion_message_email || 
                        this.mobileSmsOptIn || 
                        this.phoneCallFlag;
      if (this.member.promotion_message_email || this.member.mobileSmsOptIn || this.member.phoneCallFlag) {
        this.member.promotion_message = true;
      } else if (!this.member.promotion_message_email && !this.member.mobileSmsOptIn && !this.member.phoneCallFlag) {
        this.member.promotion_message = false;
      }
    },  
    onChange_residence() {
      this.errors.residence_id = false;
      this.member.location_id = '';
      if ([4, 5, 6].includes(this.member.residence_id)) {
        this.member.location_id = 4;
      }
      this.onChange_location();
    },
    onChange_location() {
      this.errors.location_id = false;
      this.member.region_id = '';
      if (this.member.residence_id == 4) this.member.region_id = 79;  //  其他-其他
      else if (this.member.residence_id == 5) this.member.region_id = 77; // 澳門-其他
      else if (this.member.residence_id == 6) this.member.region_id = 78; // 中國-其他
    },
    validateForm() {
      let firstInvalidRef = null;
      if (this.member.cname === '') {
        this.errors.cname = true;
        if (!firstInvalidRef) firstInvalidRef = "cname";
      }
      if (this.member.sex_id === '') {
        this.errors.sex_id = true;
        if (!firstInvalidRef) firstInvalidRef = "sex_id";
      }
      if (this.member.birth_month === '') {
        this.errors.birth_month = true;
        if (!firstInvalidRef) firstInvalidRef = "birth_month";
      }
      // Modified birth year validation - only validate if year is provided
      if (this.member.birth_year !== '' && this.member.birth_year !== null && 
          (this.member.birth_year < 1900 || this.member.birth_year > (new Date().getFullYear() - 18))) {
        this.errors.birth_year = true;
        if (!firstInvalidRef) firstInvalidRef = "birth_year";
      }
      if (this.member.age_range_id === 0) {
        this.errors.age_range_id = true;
        if (!firstInvalidRef) firstInvalidRef = "age_range_id";
      }
      if (this.member.prefix_mobile === '') {
        this.errors.prefix_mobile = true;
        if (!firstInvalidRef) firstInvalidRef = "prefix_mobile";
      }
      if (this.member.tel_mobile === '' || this.member.tel_mobile.length < 8) {
        this.errors.tel_mobile = true;
        if (!firstInvalidRef) firstInvalidRef = "tel_mobile";
      }
      if (this.member.residence_id === '') {
        this.errors.residence_id = true;
        if (!firstInvalidRef) firstInvalidRef = "residence_id";
      }
      if (this.member.location_id === '') {
        this.errors.location_id = true;
        if (!firstInvalidRef) firstInvalidRef = "location_id";
      }
      if (this.member.region_id === '') {
        this.errors.region_id = true;
        if (!firstInvalidRef) firstInvalidRef = "region_id";
      }
      if (this.member.flexCheckSign === false) {
        this.errors.flexCheckSign = true;
        if (!firstInvalidRef) firstInvalidRef = "flexCheckSign";
      }

      if (this.member.staff_name === '') {
        this.errors.staff_name = true;
        if (!firstInvalidRef) firstInvalidRef = "staff_name";
      }
      if (this.member.upd_shopid === '') {
        this.errors.upd_shopid = true;
        if (!firstInvalidRef) firstInvalidRef = "upd_shopid";
      }

      let validateRes = !Object.values(this.errors).some(value => value === true);
      if (!validateRes) this.$refs[firstInvalidRef].scrollIntoView({ behavior: 'smooth' });
      return validateRes;
    },
    getMemberTypeRank(typeDesc) {
      const typeRanks = {
        '一般會員': 1,
        '優越會員': 2,
        '尊貴會員': 3,
        '黑咭會員': 4,
        '至尊會員': 5
      };
      return typeRanks[typeDesc] || 1;
    },

    async submitForm(e) {
      console.log("submitForm");
      console.log(JSON.parse(JSON.stringify(this.member)));
      e.preventDefault();
      localStorage.setItem('vip_form_default_shopid', this.member.upd_shopid);
      let validateRes = this.validateForm();
      if (!validateRes) {
        await JSAlert.alert("請檢查輸入欄位。", "錯誤", JSAlert.Icons.Warning, "確定");
        return;
      }

      console.log(JSON.parse(JSON.stringify(this.original_member)));
      console.log(JSON.parse(JSON.stringify(this.member)));
      var isEdit = this.isEditData();
      if (!isEdit) {
        await JSAlert.alert("沒有需要更改的資料。", "錯誤", JSAlert.Icons.Warning, "確定");
        return;
      }

      // const fullPhoneNumber = "+" + this.member.prefix_mobile + this.member.tel_mobile;
      let fullPhoneNumber;
      if (this.member.prefix_mobile === "0000") {
        fullPhoneNumber = "+" + this.member.tel_mobile;
      } else {
        fullPhoneNumber = "+" + this.member.prefix_mobile + this.member.tel_mobile;
      }
      
      const currentDateObj = new Date(this.currentDate);

      // 計算到期日期（根據會員類型）
      const calculateExpiryDate = (memberTypeDesc) => {
        if (memberTypeDesc === '至尊會員') {
          return '2099-12-31';
        }

        const currentDateObj = new Date(this.currentDate);
        const expiryDate = new Date(currentDateObj);
        expiryDate.setFullYear(currentDateObj.getFullYear() + 1);
        expiryDate.setDate(expiryDate.getDate() - 1);
        return expiryDate.toISOString().split('T')[0];
      };

      // const expiryDate = new Date(currentDateObj);
      // expiryDate.setFullYear(currentDateObj.getFullYear() + 1);
      // expiryDate.setDate(expiryDate.getDate() - 1);

      const birthYear = this.member.birth_year || 1900; // Default to 1900 if empty
      const birthMonth = this.member.birth_month || 1;

      // Create date of birth safely
      let dateOfBirth;
      try {
        dateOfBirth = new Date(Date.UTC(parseInt(birthYear), parseInt(birthMonth) - 1, 1)).toISOString().split('T')[0];
      } catch (error) {
        // Fallback if date creation fails
        dateOfBirth = "1900-01-01";
      }

      const currentMemberTypeDesc = this.selectMemberTypes.find(t => t.prefix === this.member.prefix)?.cname || this.mappedMemberType;
      const memStatusId = this.member.memStatusId ? this.member.memStatusId.toString() : "1";
      const memberTierExpiryDate = calculateExpiryDate(currentMemberTypeDesc);

      let submit_data = {
        memberNo: this.member.memberNo,
        phone: fullPhoneNumber,
        chineseName: this.member.cname,
        englishName: this.member.cname, // Add if available
        gender: this.member.sex_id.toString(),
        memBodDay: "1", // Default day if not available
        memBodMonth: this.member.birth_month ? this.member.birth_month.toString() : '',
        memBodYear: this.member.birth_year ? this.member.birth_year.toString() : '',
        email: this.member.Email,
        address: this.member.address,
        district: this.selectLocations.find(l => l.region_id == this.member.location_id)?.region || '',
        region: this.selectSites.find(r => r.region_id == this.member.region_id)?.region || '',
        optIn: this.member.promotion_message_email ? "1" : "2",
        mobileSmsOptIn: this.member.mobileSmsOptIn ? "1" : "2",
        phoneCallFlag: this.member.phoneCallFlag ? "1" : "2",
        //memberTypeDesc: this.mappedMemberType,
        memberTypeDesc: currentMemberTypeDesc,
        patientAge: (currentDateObj.getFullYear() - this.member.birth_year).toString(),
        patientAgeGroup: "",
        ageRangeId: this.member.age_range_id.toString(),
        memStatusId: memStatusId,
        maritalStatus: "", 
        // memPointApps: this.member.memPointApps ? this.member.memPointApps : 0,
        // memPointRetail: this.member.memPointRetail ? this.member.memPointRetail : 0,
        lastModified: this.currentDate,
        hashedPhone: SHA256(fullPhoneNumber).toString(enc.Hex), // hashed phone number
        memCreatedShopId: this.memCreatedShopId ? this.memCreatedShopId : this.member.upd_shopid,
        memJoinDate: this.member.memJoinDate ? this.member.memJoinDate : this.currentDate,
        memberTierExpiryDate: this.member.memberTierExpiryDate || memberTierExpiryDate,
        dateOfBirth: dateOfBirth, // YYYY-MM-DD format
        updateSource: "WEB_FORM_UPDATE_MEMBER",
        updStaffId: this.member.staff_name,
        updShopId: this.member.upd_shopid,
      };

      // 如果是至尊會員，強制設定到期日期為 2099-12-31
      if (currentMemberTypeDesc === '至尊會員') {
        submit_data.memberTierExpiryDate = '2099-12-31';
      }

      // Check if member type changed - ADD THIS AFTER submit_data IS CREATED
      //const currentMemberTypeDesc = this.selectMemberTypes.find(t => t.prefix === this.member.prefix)?.cname || '';
      const originalMemberTypeDesc = this.mappedMemberType;
      const isMemberTypeChanged = currentMemberTypeDesc !== originalMemberTypeDesc;
      
      if (isMemberTypeChanged) {
        const now = new Date().toLocaleString('sv', { 
          timeZone: 'Asia/Hong_Kong' 
        }).replace(' ', 'T');
        const nowDateOnly = new Date().toLocaleDateString('sv', { 
          timeZone: 'Asia/Hong_Kong' 
        });
        
        // Determine if it's an upgrade or downgrade
        const currentRank = this.getMemberTypeRank(currentMemberTypeDesc);
        const originalRank = this.getMemberTypeRank(originalMemberTypeDesc);
        
        submit_data.tierChangeTime = now;
        
        if (currentRank > originalRank) {
          // Upgrade
          submit_data.tierUpgradeDate = nowDateOnly;
          submit_data.tierDowngradeDate = null; // Clear downgrade date if upgrading
        } else if (currentRank < originalRank) {
          // Downgrade
          submit_data.tierDowngradeDate = nowDateOnly;
          submit_data.tierUpgradeDate = null; // Clear upgrade date if downgrading
        }

        // 如果是至尊會員，到期日期設為 2099-12-31
        if (currentMemberTypeDesc === '至尊會員') {
          submit_data.memberTierExpiryDate = '2099-12-31';
        } else {
          // 其他會員類型使用計算的到期日期
          submit_data.memberTierExpiryDate = memberTierExpiryDate;
        }
      }

      // submit 
      let submit_member = new Member(this.member);
      submit_member.updatePropsBeforeUpdate();
      console.log(JSON.parse(JSON.stringify(submit_member)));
      let loader = JSAlert.loader("更新資料中，請稍候...");
      try {
        const response = await axiosClient.patch('Contact/update', submit_data);
        loader.dismiss();
        console.log(response.data);
        await JSAlert.alert("成功！", "更新會員資料", JSAlert.Icons.Success, "確定");
        this.$router.push({ name: 'home' });
      } catch (e) {
        loader.dismiss();
        console.log(e);
        await JSAlert.alert("無法更新會員資料。錯誤訊息：<br>" + JSON.stringify(e?.response?.data || ''), "錯誤", JSAlert.Icons.Failed, "確定");
      }

    },
    isEditData() {
      if (this.original_member.cname != this.member.cname) return true;
      if (this.original_member.sex_id != this.member.sex_id) return true;
      if (this.original_member.birth_month != this.member.birth_month) return true;
      if (this.original_member.birth_year != this.member.birth_year) return true;
      if (this.original_member.age_range_id != this.member.age_range_id) return true;
      if (!this.areEqual(this.original_member.Email, this.member.Email)) return true;
      if (this.original_member.prefix_mobile != this.member.prefix_mobile) return true;
      if (this.original_member.tel_mobile != this.member.tel_mobile) return true;
      if (this.original_member.region_id != this.member.region_id) return true;
      if (!this.areEqual(this.original_member.address, this.member.address)) return true;
      if (this.original_member.promotion_message != this.member.promotion_message) return true;

      console.log("isEditData is false");
      return false;
    },
    areEqual(value1, value2) {
      // Check if both values are null, undefined, or empty string
      if ((value1 === null || value1 === undefined || value1 === "") &&
        (value2 === null || value2 === undefined || value2 === "")) {
        return true;
      }

      // Use strict equality for other comparisons
      return value1 === value2;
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

h1 {
  text-align: center;
}

.mandatory::before {
  content: "*";
  color: red;
}

.title-bar {
  background-color: #F6821F;
  color: black;
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 10px;
  cursor: move;
}

.title-bar h1 {
  margin: 0;
  font-size: 18px;
  font-weight: bold;
}

.label-remark {
  font-size: 0.75rem;
  color: #F6821F;
}

.link {
  cursor: pointer;
  color: blue;
  text-decoration: underline;
}

/* input error remark */
.error {
  color: red;
}

input,
select {
  scroll-margin-top: 40px;
}

/* Custom styles for disabled checkboxes */
/* .child-checkbox input[type="checkbox"]:disabled { */
.child-checkbox {
  opacity: 1 !important;
  /* Keep the opacity normal */
  cursor: not-allowed;
  /* Change cursor to indicate it's not clickable */
}

.child-checkbox-label {
  opacity: 1 !important;
  /* Keep the opacity normal */
  cursor: not-allowed;
  /* Change cursor to indicate it's not clickable */
  font-size: 0.75rem;
}
</style>