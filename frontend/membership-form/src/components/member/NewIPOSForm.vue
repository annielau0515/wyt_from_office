<template>
  <div class="form-container">
    <img src="@/assets/wai-yuen-tong-logo.png" alt="wai-yuen-tong-logo" class="wyt-logo" width="80" height="50">
    <form class="row g-3" id="update-form" @submit="submitForm">
      <h1>位元殿堂 (IPOS舊會員申請表格)</h1>
      <!-- <button type="button" class="btn btn-primary" id="debugBtn">Debug</button> -->

      <div class="title-bar">
        <h1>個人資料</h1>
      </div>

      <p>附有（<span style="color:red;">*</span>）號之部份為必填項目，否則我們將不能處理閣下之申請</p>

      <div class="col-auto">
        <label for="inputCname" class="form-label mandatory">
          <span>姓名</span>
          <span class="label-remark">需與任何身份證明文件上資料相同</span>
        </label>
        <input type="text" class="form-control" id="inputCname" placeholder="" v-model.trim="member.cname" ref="cname"
          @input="() => errors.cname = false">
        <div class="error" v-show="errors.cname">請輸入姓名</div>
      </div>

      <div class="col-auto">
        <label for="selectGender" class="form-label mandatory">性別</label>
        <select class="form-select" id="selectGender" v-model="member.sex_id" ref="sex_id"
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
        <select class="form-select" id="selectMonth" v-model="member.birth_month" ref="birth_month"
          @change="() => errors.birth_month = false">
          <option disabled value="">請選擇</option>
          <option v-for="i in 12" :key="i" :value="i">{{ i }}</option>
        </select>
        <div class="error" v-show="errors.birth_month">請選擇出生月份</div>
      </div>

      <div class="col-auto">
        <label for="year" class="form-label">出生年份</label>
        <input type="number" class="form-control" id="inputYear" v-model="member.birth_year" ref="birth_year"
          @input="() => errors.birth_year = false" @blur="onChange_birth_year">
        <div class="error" v-show="errors.birth_month">請輸入正確的出生年份</div>
      </div>

      <div class="col-auto">
        <label for="inputAge" class="form-label mandatory">年齡組別</label>
        <div class="input-group has-validation">
          <select class="form-select" id="selectAge" ref="age_range_id" v-model="member.age_range_id"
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
        <input type="email" class="form-control" id="inputEmail" placeholder="" v-model.trim="member.Email" ref="email"
          @input="() => errors.email = false">
        <div class="error" v-show="errors.email">請輸入正確的電郵地址</div>
      </div>

      <div></div>

      <div class="col-auto">
        <label for="inputPhone" class="form-label mandatory">聯絡電話</label>
        <div class="input-group has-validation">
          <select class="form-select" id="selectCountry" v-model="member.prefix_mobile" @change="onChange_prefix_mobile"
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
            <option value="other">其他</option>
          </select>

          
          <!-- 其他选项的输入框 -->
          <input v-if="member.prefix_mobile === 'other'" 
             type="text" 
             class="form-control" 
             id="inputOtherPrefix"
             placeholder="請輸入區號,例如:818"
             v-model.trim="member.other_prefix"
             @input="() => errors.other_prefix = false"
             maxlength="6">

          <input type="tel" inputmode="tel" class="form-control" id="inputPhone" placeholder="聯絡電話"
            :maxlength="tel_mobile_len" v-model.trim="member.tel_mobile" ref="tel_mobile"
            @input="validatePhoneNumber">
          <div class="error col-12" v-show="errors.prefix_mobile || errors.tel_mobile || errors.other_prefix">{{ getPhoneErrorMessage() }}</div>
        </div>
      </div>

      <div></div>

      <label for="inputAddress" class="fw-bold">通訊地址</label>
      <div class="col-auto">
        <label for="selectResidence" class="form-label mandatory">居住地</label>
        <select class="form-select" id="selectResidence" v-model="member.residence_id" @change="onChange_residence"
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
          :disabled="selectLocations_disabled" ref="location_id">
          <option disabled value="">請選擇</option>
          <option v-for="location in selectLocations_filter" :key="location.id" :value="location.region_id">{{
            location.region }}</option>
        </select>
        <div class="error" v-show="errors.location_id">請選擇地區</div>
      </div>

      <div class="col-sm">
        <label for="selectSite" class="form-label mandatory">分區</label>
        <select class="form-select" id="selectSite" v-model="member.region_id" :disabled="selectSites_disabled"
          @change="() => errors.region_id = false" ref="region_id">
          <option selected disabled value="">請選擇</option>
          <option v-for="region in selectSites_filter" :key="region.id" :value="region.region_id">{{ region.region }}
          </option>
        </select>
        <div class="error" v-show="errors.region_id">請選擇分區</div>
      </div>

      <div class="col-sm">
        <label for="inputStreet" class="form-label">街</label>
        <input class="form-control" id="inputStreet" v-model.trim="member.street">
      </div>

      <div></div>

      <div class="col-sm">
        <label for="inputBuilding" class="form-label">屋邨 / 屋苑 / 大廈</label>
        <input class="form-control" id="inputBuilding" v-model.trim="member.building">
      </div>

      <div class="col-sm">
        <label for="inputBuildingNumber" class="form-label">座數</label>
        <input class="form-control" id="inputBuildingNumber" v-model.trim="member.buildingNumber">
      </div>

      <div class="col-sm">
        <label for="inputFloor" class="form-label">樓層</label>
        <input class="form-control" id="inputFloor" v-model.trim="member.floor">
      </div>

      <div class="col-sm">
        <label for="inputFlat" class="form-label">單位</label>
        <input class="form-control" id="inputFlat" v-model.trim="member.flat">
      </div>

      <div class="form-check">
        <input class="form-check-input" type="checkbox" id="flexCheckSign" v-model="member.flexCheckSign"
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
        <input class="form-check-input" type="checkbox" id="flexCheckMsn" 
               v-model="member.promotion_message"
               @change="handleMasterCheckboxChange"
          ref="flexCheckMsn" @click="() => errors.flexCheckMsn = false">
        <label class="form-check-msn" for="flexCheckMsn">
          本人希望接收由位元堂的關聯公司及營銷合作伙伴發放的新聞、更新和優惠等資訊，詳情載於上述個人資料收集的聲明及目的。
        </label>

        <div class="form-check form-check-inline ms-4">
          <input class="form-check-input" type="checkbox" id="flexCheckSMS" 
                 v-model="member.mobileSmsOptIn"
                 @change="handleSubCheckboxChange">
          <label class="form-check-label small" for="flexCheckSMS">訊息 (社交媒體通訊軟件/電話短訊)</label>
        </div>

        <div class="form-check form-check-inline ms-4">
          <input class="form-check-input" type="checkbox" id="flexCheckEmail" 
                 v-model="member.promotion_message_email"
                 @change="handleSubCheckboxChange">
          <label class="form-check-label small" for="flexCheckEmail">電郵</label>
        </div>

        <div class="form-check form-check-inline ms-3">
          <input class="form-check-input" type="checkbox" id="flexCheckCall" 
                 v-model="member.phoneCallFlag"
                 @change="handleSubCheckboxChange">
          <label class="form-check-label small" for="flexCheckCall">電話</label>
        </div>
      </div>

      <div class="col-auto">
        <label for="inputDate" class="form-label">日期</label>
        <input type="date" class="form-control" id="inputDate" v-model="currentDate" disabled />
      </div>

      <div class="title-bar">
        <h1>會籍資料 (由職員填寫)</h1>
      </div>

      <div class="col-auto">
        <label for="selectMemberType" class="form-label mandatory">會員類別</label>
        <select class="form-select" id="selectMemberType" v-model="member.prefix" ref="prefix"
          @change="() => errors.prefix = false">
          <option disabled value="">請選擇</option>
          <option v-for="type in selectMemberTypes" :key="type.id" :value="type.prefix">{{
            `${type.cname}(${type.prefix})` }}</option>
        </select>
        <div class="error" v-show="errors.prefix">請選擇會員類別</div>
      </div>

      <div class="title-bar">
        <h1>OFFICE專用</h1>
      </div>

      <p style="font-size: 14px" class="mandatory" ref="insert_inv_type">已核對相關合資格之發票</p>
      <p v-if="member.prefix" style="font-size: 12px; color: #666; margin-bottom: 10px;">
        您選擇的會員類別是「{{ getMemberTypeDescFromPrefix(member.prefix) }}」，請選擇對應的選項。
      </p>
      <div class="form-check" v-for="type in filteredInsertInvTypes" :key="type.id">
        <input class="form-check-input" type="radio" name="insert_inv_type" :id="'insert_inv_type_' + type.id"
          v-model="member.insert_inv_type" :value="type.value" @input="() => errors.insert_inv_type = false">
        <label class="form-check-label" :for="'insert_inv_type_' + type.id">{{ type.name }}</label>
      </div>
      <!-- <div class="form-check" v-for="type in insert_inv_type_others" :key="type.id">
        <input class="form-check-input" type="radio" name="insert_inv_type" :id="'insert_inv_type_' + type.id"
          v-model="member.insert_inv_type" :value="type.value" @input="() => errors.insert_inv_type = false">
        <label class="form-check-label" :for="'insert_inv_type_' + type.id">{{ type.name }}</label>
      </div> -->
      <div class="error" v-show="errors.insert_inv_type">請選擇</div>


      <div class="col-auto">
        <label class="form-label" for="inputCardID">發咭日期</label>
        <input type="date" class="form-control" id="inputCardID" disabled v-model="currentDate">
      </div>

      <div class="col-auto">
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

      <div class="col-auto">
        <label for="inputShopID" class="form-label mandatory">分店編號</label>
        <select class="form-select" id="selectShop" v-model="member.crt_shopid" ref="crt_shopid"
          @change="() => errors.crt_shopid = false">
          <option disabled value="">請選擇</option>
          <option v-for="shop in selectShops" :key="shop.id" :value="shop.Shopid">{{ shop.Sname }}</option>
          <option value="Office">Office</option>
        </select>
        <div class="error" v-show="errors.crt_shopid">請選擇分店編號</div>
      </div>

      <button class="btn btn-success" type="submit">創建</button>
      <router-link :to="{ name: 'home' }" class="btn btn-secondary" role="button">返回</router-link>

      <!-- <div id="modal" class="modal">
        <div class="modal-content"> -->
          <!-- <span class="close-button">&times;</span> -->
          <!-- <h2>成功!</h2>
          <p>您已成功修改個人資料。</p>

          <a href="front.html" class="btn btn-outline-success" role="button">確定</a>
        </div>
      </div> -->
      <TNCPopupCustomDialog ref="TNCPopup"></TNCPopupCustomDialog>
      <PrivatePopupCustomDialog ref="PrivatePopup"></PrivatePopupCustomDialog>
    </form>
  </div>
</template>
<script>
import axiosClient from '@/router/axios';
// import TNCPopup from './TNCPopup.vue';
import Member from '@/models/IPOSmember';
import JSAlert from 'js-alert';
import axios from 'axios';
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
        crt_shopid: false,
        insert_inv_type: false,
        other_prefix: false,
      },
      // insert_inv_type
      insert_inv_types: [
        // { id: 2, name: '優越會員：員工試用AI問診機', value: '優越會員：員工試用AI問診機' },
        { id: 3, name: '優越會員：AI問診機', value: '優越會員：AI問診機' },
        { id: 4, name: '優越會員：展覽專用', value: '優越會員：展覽專用' },
        { id: 5, name: '優越會員：單一消費滿港幣/澳門幣$500 之發票 或 中醫診症顧客', value: '優越會員：單一消費滿港幣/澳門幣$500 之發票 或 中醫診症顧客' },
        //{ id: 4, name: '尊貴會員：單一消費滿港幣/澳門幣$1,500之發票', value: '尊貴會員：單一消費滿港幣/澳門幣$1,500之發票' },
        { id: 2, name: '尊貴會員：港才薈T.Gather尊享入會優惠', value: '尊貴會員：港才薈T.Gather尊享入會優惠' },
        { id: 6, name: '尊貴會員：單一消費或一年內累積滿港幣/澳門幣$10,000之發票', value: '尊貴會員：單一消費或一年內累積滿港幣/澳門幣$10,000之發票' },
        { id: 7, name: '黑咭會員：單一消費或一年內累積滿港幣/澳門幣$30,000之發票', value: '黑咭會員：單一消費或一年內累積滿港幣/澳門幣$30,000之發票' },
        { id: 8, name: '至尊會員：由管理層推薦及批核', value: '至尊會員：由管理層推薦及批核' },
        { id: 1, name: '一般會員：單一消費$499 或以下', value: '一般會員：單一消費$499 或以下' },
      ],
      insert_inv_type_others: [],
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
    filteredInsertInvTypes() {
      const currentMemberTypeDesc = this.getMemberTypeDescFromPrefix(this.member.prefix);
        
      // 如果没有选择会员类型，显示所有选项
      if (!currentMemberTypeDesc || currentMemberTypeDesc === '') {
        return [...this.insert_inv_types, ...this.insert_inv_type_others];
      }
      
      // 根据会员类型筛选选项
      return [...this.insert_inv_types, ...this.insert_inv_type_others].filter(type => {
        // 只显示包含当前会员类型描述的选项
        return type.name.includes(currentMemberTypeDesc);
      });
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
    let mem_no = this.$route.query?.mem_no || '';
    if (mem_no == '') {
      await JSAlert.alert("會員編號不正確。", "錯誤", JSAlert.Icons.Warning, "確定");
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
      // other invoice type
      await this.getOtherInsertInvTypes();
      console.log(this.insert_inv_type_others);

      const mem_response = await axiosClient.get('Member/CustInfoByMemNo', { params: { mem_no } });
      //console.log('API Response:', mem_response.data); // Check the actual structure

      //const mem_response = await axiosClient.get('Contact/TcmSearch', { params: { CustomerID } });
      //const memberData = mem_response.data[0];
      const memberData = Array.isArray(mem_response.data) ? mem_response.data[0] : mem_response.data;

      this.original_member = new Member(memberData);
      this.member = new Member(memberData);

      // birth_year
      if (this.original_member.birth_year == 0) this.original_member.birth_year = null;
      if (this.member.birth_year == 0) this.member.birth_year = null;
      
      if (this.original_member.memberTypeDesc) {
        this.member.prefix = this.getPrefixFromTypeDesc(this.original_member.memberTypeDesc);
      }

      this.updateAddressFields(memberData.district, memberData.region);

      this.member.promotion_message = memberData.promotion_message === true;
      this.member.promotion_message_email = memberData.promotion_message_email === true;
      this.member.mobileSmsOptIn = memberData.mobileSmsOptIn === true;
      this.member.phoneCallFlag = memberData.phoneCallFlag === true;

      //update residence_id, location_id, region_id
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
        this.member.crt_shopid = shopid;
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
    getMemberTypeDescFromPrefix(prefix) {
     const typeMap = {
       'A': '一般會員',
       'V': '尊貴會員',
       'T': '黑咭會員',
       'C': '優越會員',
       'X': '至尊會員'
     };
     return typeMap[prefix] || '';
    },
    validatePhoneNumber() {
      this.member.tel_mobile = this.member.tel_mobile.replace(/\D/g, '');
      this.errors.tel_mobile = false;
    },
    // updateAddressFields(district, region){
    //   if (district === '香港' || district === '九龍' || district === '新界') {
    //     this.member.residence_id = 1;
    //   } else if (district === '澳門') {
    //     this.member.residence_id = 5;
    //   } else if (district === '中國') {
    //     this.member.residence_id = 6;
    //   } else {
    //     this.member.residence_id = 4;
    //   }

    //   if (district === '香港'){
    //     this.member.location_id = 1;
    //   } else if (district === '九龍') {
    //     this.member.location_id = 2;
    //   } else if (district === '新界') {
    //     this.member.location_id = 3;
    //   } else {
    //     this.member.location_id = 4;
    //   }

    //   const foundRegion = this.selectSites.find(r => r.region == region);
    //   if (foundRegion) {
    //     this.member.region_id = foundRegion.region_id;
    //   } else {
    //     if (this.member.residence_id === 5) {
    //       this.member.region_id = 77; // 澳門-其他
    //     } else if (this.member.residence_id === 6) {
    //       this.member.region_id = 78; // 中國-其他
    //     } else {
    //       this.member.region_id = 79; // 其他-其他
    //     }
    //   }
    // },
    updateAddressFields(district, region) {
    // Find the region object from selectSites
    const foundRegion = this.selectSites.find(r => r.region === region);
  
    if (foundRegion) {
      this.member.region_id = foundRegion.region_id;
    
      // Set location_id based on parent_region_id
      if ([1, 2, 3].includes(foundRegion.parent_region_id)) {
        // Hong Kong regions (香港, 九龍, 新界)
        this.member.location_id = foundRegion.parent_region_id;
        this.member.residence_id = 1; // 香港
      } else if (foundRegion.parent_region_id === 5) {
        // Macau
        this.member.location_id = 4; // 其他 (for Macau/China/Other)
        this.member.residence_id = 5; // 澳門
      } else if (foundRegion.parent_region_id === 6) {
        // China
        this.member.location_id = 4; // 其他
        this.member.residence_id = 6; // 中國內地
      } else {
        // Other
        this.member.location_id = 4; // 其他
        this.member.residence_id = 4; // 其他
        this.member.region_id = 79; // 其他
      }
    } else {
      // Fallback if region not found
      if (district === '香港') {
        this.member.location_id = 1;
        this.member.residence_id = 1;
      } else if (district === '九龍') {
        this.member.location_id = 2;
        this.member.residence_id = 1;
      } else if (district === '新界') {
        this.member.location_id = 3;
        this.member.residence_id = 1;
      } else if (district === '澳門') {
        this.member.location_id = 4;
        this.member.residence_id = 5;
      } else if (district === '中國') {
        this.member.location_id = 4;
        this.member.residence_id = 6;
      } else {
        this.member.location_id = 4;
        this.member.residence_id = 4;
      }
    }
  },
    extractPhoneNumber(fullPhoneNumber) {
      const digitsOnly = fullPhoneNumber.replace(/\D/g, '');
      if (digitsOnly.startsWith('852')) {
        return digitsOnly.substring(3);
      } else if (digitsOnly.startsWith('853')) {
        return digitsOnly.substring(3);
      } else if (digitsOnly.startsWith('86')) {
        return digitsOnly.substring(2);
      } return digitsOnly;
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
        case "other": // 其他选项
          this.member.residence_id = 4;
          this.tel_mobile_len = 15;
          this.member.other_prefix = ''; // 清空之前的输入
          break;
        default:
          this.member.residence_id = 4;
          this.tel_mobile_len = 15;
      }
      this.validatePhoneNumber();
      this.onChange_residence();
    },
    onChange_residence() {
      this.errors.residence_id = false;
      this.member.location_id = '';
      if ([4, 5, 6].includes(this.member.residence_id)) {
        this.member.location_id = 4;
      }
      this.onChange_location();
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
      if (this.member.promotion_message_email || this.member.mobileSmsOptIn || this.member.phoneCallFlag) {
        this.member.promotion_message = true;
      } else if (!this.member.promotion_message_email && !this.member.mobileSmsOptIn && !this.member.phoneCallFlag) {
        this.member.promotion_message = false;
      }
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
      if (this.member.prefix_mobile === 'other' && this.member.other_prefix === '') {
        this.errors.other_prefix = true;
        if (!firstInvalidRef) firstInvalidRef = "prefix_mobile"; // 滚动到同一个位置
      }
      if (this.member.tel_mobile === '' || this.member.tel_mobile.length < 8) {
        this.errors.tel_mobile = true;
        if (!firstInvalidRef) firstInvalidRef = "tel_mobile";
      } else if ((this.member.prefix_mobile === '852' || this.member.prefix_mobile === '853') && /^[1-3]/.test(this.member.tel_mobile)) {
        this.errors.tel_mobile = true;
        if (!firstInvalidRef) firstInvalidRef = "tel_mobile";
      } else if (this.member.prefix_mobile === '86' && this.member.tel_mobile.length < 10) {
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
      if (this.member.crt_shopid === '') {
        this.errors.crt_shopid = true;
        if (!firstInvalidRef) firstInvalidRef = "crt_shopid";
      }
      if (!this.member.insert_inv_type) {
        this.errors.insert_inv_type = true;
        if (!firstInvalidRef) firstInvalidRef = "insert_inv_type";
      } else {
        // 检查所选选项是否与会员类型匹配
        const currentMemberTypeDesc = this.getMemberTypeDescFromPrefix(this.member.prefix);
        const selectedOption = [...this.insert_inv_types, ...this.insert_inv_type_others]
          .find(type => type.value === this.member.insert_inv_type);

        if (selectedOption && !selectedOption.name.includes(currentMemberTypeDesc)) {
          this.errors.insert_inv_type = true;
          if (!firstInvalidRef) firstInvalidRef = "insert_inv_type";
        }
      }

      let validateRes = !Object.values(this.errors).some(value => value === true);
      if (!validateRes) this.$refs[firstInvalidRef].scrollIntoView({ behavior: 'smooth' });
      return validateRes;
    },
    getPhoneErrorMessage() {
      if (this.errors.prefix_mobile) return '請選擇電話區號';
      if (this.errors.other_prefix) return '請輸入其他區號';
      if (this.errors.tel_mobile) return '請輸入正確的聯絡電話';
      return '請輸入正確的聯絡電話';
    },
    async submitForm(e) {
      console.log("submitForm");
      console.log(JSON.parse(JSON.stringify(this.member)));
      e.preventDefault();
      localStorage.setItem('vip_form_default_shopid', this.member.crt_shopid);
      let validateRes = this.validateForm();
      if (!validateRes) {
        await JSAlert.alert("請檢查輸入欄位。", "錯誤", JSAlert.Icons.Warning, "確定");
        return;
      }

      // console.log(JSON.parse(JSON.stringify(this.original_member)));
      // console.log(JSON.parse(JSON.stringify(this.member)));
      // var isEdit = this.isEditData();
      // if (!isEdit) {
      //   await JSAlert.alert("沒有需要更改的資料。", "錯誤", JSAlert.Icons.Warning, "確定");
      //   return;
      // }

      // const fullPhoneNumber = "+" + this.member.prefix_mobile + this.member.tel_mobile;
      const prefix = this.member.prefix_mobile === 'other' ? this.member.other_prefix : this.member.prefix_mobile;
      const fullPhoneNumber = "+" + prefix + this.member.tel_mobile;
      
      const currentDateObj = new Date(this.currentDate);
      const expiryDate = new Date(currentDateObj);
      expiryDate.setFullYear(currentDateObj.getFullYear() + 1);
      expiryDate.setDate(expiryDate.getDate() - 1);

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

      let submit_data = {
        memberNo: this.member.mem_no,
        phone: fullPhoneNumber,
        chineseName: this.member.cname,
        englishName: this.member.cname, // Add if available
        gender: this.member.sex_id.toString(),
        memBodDay: "1", // Default day if not available
        memBodMonth: this.member.birth_month?.toString() || "", // FIXED: null-safe
        memBodYear: this.member.birth_year?.toString() || "", // FIXED: null-safe
        email: this.member.Email,
        address: this.member.street + ' ' + this.member.building + ' ' + this.member.buildingNumber + ' ' + this.member.floor + ' ' + this.member.flat,
        district: this.selectLocations.find(l => l.region_id == this.member.location_id)?.region || '',
        region: this.selectSites.find(r => r.region_id == this.member.region_id)?.region || '',
        optIn: this.member.promotion_message_email ? "1" : "2",
        mobileSmsOptIn: this.member.mobileSmsOptIn ? "1" : "2",
        phoneCallFlag: this.member.phoneCallFlag ? "1" : "2",
        memberTypeDesc: this.selectMemberTypes.find(t => t.prefix === this.member.prefix)?.cname || '',
        patientAge: (currentDateObj.getFullYear() - this.member.birth_year).toString(),
        patientAgeGroup: "",
        ageRangeId: this.member.age_range_id.toString(),
        memStatusId: "1",
        maritalStatus: "", 
        lastModified: this.currentDate,
        hashedPhone: SHA256(fullPhoneNumber).toString(enc.Hex), // hashed phone number
        memCreatedShopId: this.member.crt_shopid,
        memJoinDate: this.member.memJoinDate ? this.member.memJoinDate : this.currentDate,
        memberTierExpiryDate: this.member.memberTierExpiryDate ? this.member.memberTierExpiryDate : expiryDate.toISOString().split('T')[0],
        dateOfBirth: dateOfBirth, // YYYY-MM-DD format
        insertInvType: this.member.insert_inv_type,
        insertSource: "WEB_FORM_NEW_MEMBER",
        crtStaffId: this.member.staff_name, 
        memPointRetail: this.member.point_bal,
        tierAccumulatedSpending: this.member.amount_total
      };

      // submit 
      let submit_member = new Member(this.member);
      submit_member.updatePropsBeforeUpdate();
      console.log(JSON.parse(JSON.stringify(submit_member)));
      let loader = JSAlert.loader("提交資料中，請稍候...");
      try {
        const response = await axiosClient.patch('Contact/upsert', submit_data);
        loader.dismiss();
        let msg = response.data;
        console.log(msg);
        this.saveNewMemRecordToLocalStorage(msg, submit_data);
        await JSAlert.alert(msg, "登記會員資料", JSAlert.Icons.Success, "確定");
        this.$router.push({ name: 'home' });
      } catch (e) {
        loader.dismiss();
        console.log(e);
        await JSAlert.alert("無法創建會員資料。錯誤訊息：<br>" + JSON.stringify(e?.response?.data || ''), "錯誤", JSAlert.Icons.Failed, "確定");
      }

    },
    getCurrentDateTimeStr() {
      const dt = new Date();
      return dt.getFullYear().toString() + '-' +
        (dt.getMonth() + 1).toString().padStart(2, '0') + '-' +
        (dt.getDate()).toString().padStart(2, '0') + ' ' +
        (dt.getHours()).toString().padStart(2, '0') + ':' +
        (dt.getMinutes()).toString().padStart(2, '0');
    },
    async getOtherInsertInvTypes() {
      const url = process.env.VUE_APP_PUBLIC_PATH + 'insert_inv_type.csv';
      try {
        const response = await axios.get(url);  // non api call
        const text = response.data;
        console.log(text);
        const lines = text.split('\n');
        const res = [];
        let start_id = 101;
        for (let i = 0; i < lines.length; i++) {
          const items = lines[i].split(',').map(s => s.trim());
          if (items.length != 3) continue;
          let startDt = items[0];
          let endDt = items[1];
          let name = items[2];
          let currentDate = new Date().toISOString().substring(0, 10);
          if (currentDate >= startDt && currentDate <= endDt) {
            res.push({ id: start_id, name: name, value: name });
            start_id++;
          }
        }

        this.insert_inv_type_others = res;
      } catch (e) {
        console.log("Error at getOtherInsertInvTypes");
        console.log(e);
      }
      
    },
    saveNewMemRecordToLocalStorage(msg, submit_data) {
      const key = process.env.VUE_APP_LOCALSTORAGE_KEY_NEW_MEMBERS;
      console.log(key);
      let obj = {
        createdDate: this.getCurrentDateTimeStr(),
        chineseName: submit_data.chineseName,
        //chineseName: submit_member.chineseName,
        // prefix_mobile: submit_member.prefix_mobile,
        // tel_mobile: submit_member.tel_mobile,
        phone: submit_data.phone,
        msg: msg,
      };
      let dataStr = localStorage.getItem(key);
      let data = [];
      if (dataStr) {
        try {
          data = JSON.parse(dataStr);
        } catch (e) {
          console.log("Cannot parse localstorage data");
          console.log(e);
          data = [];
        }
      }
      data.unshift(obj);

      const newDataStr = JSON.stringify(data);
      localStorage.setItem(key, newDataStr);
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