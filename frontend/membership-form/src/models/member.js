export default class Member {
  familyName = ''; // for input 姓氏
  name = ''; // for input 名字
  residence_id = ''; // for input 居住地
  location_id = ''; // for input 地區
  street = ''; // for input 街
  building = ''; // for input 屋邨 / 屋苑 / 大廈
  buildingNumber = ''; // for input 座數
  floor = ''; // for input 樓層
  flat = ''; // for input 單位
  flexCheckSign = true; // for input checkbox TNC
  flexCheckSell = false; // for input checkbox flexCheckSell

  cname = '';
  sex_id = '';
  birth_month = '';
  birth_year = '';
  age_range_id = 0;
  prefix_mobile = '852';
  tel_mobile = '';
  region_id = '';
  Email = '';
  address = '';
  staff_name = '';
  crt_shopid = '';

  promotion_message = true;
  mobileSmsOptIn = true;
  promotion_message_email = true;
  phoneCallFlag = true;
  
  prefix = '';
  mem_id = null;

  mem_no = '';
  mem_type_id = 1;
  upd_shopid = '';

  insert_inv_type = '';

  // for Emarsys Contact
  memberTypeDesc = '';
  memBodDay = '';
  memBodMonth = '';
  memBodYear = '';
  memCreatedShopId = '';
  memStatusId = '';
  optIn = '';
  district = '';
  region = '';

  insertSource = '';
  //insertInvType = '';
  updateSource = '';
  //crt_staffId = '';
  updStaffId = '';
  tierChangeTime = '';
  tierDowngradeDate = '';
  tierUpgradeDate = '';
  
  other_prefix = '';


  constructor(obj) {
    Object.assign(this, obj);
    if (obj) {
      this.cname = obj.chineseName || '';
      this.sex_id = obj.gender || '';
      this.birth_month = parseInt(obj.memBodMonth) || '';
      this.birth_year = parseInt(obj.memBodYear) || '';
      this.age_range_id = obj.ageRangeId || 0;
      this.prefix_mobile = obj.prefixMobile || '852';
      this.region_id = obj.region || '';
      this.Email = obj.email || '';
      this.address = obj.address || '';
      // this.crt_shopid = obj.memCreatedShopId || '';
      this.memStatusId = obj.memStatusId || '';
      this.tierChangeTime = obj.tierChangeTime || '';
      this.tierDowngradeDate = obj.tierDowngradeDate || '';
      this.tierUpgradeDate = obj.tierUpgradeDate || '';

      if (this.promotion_message_email || this.mobileSmsOptIn || this.phoneCallFlag) {
        this.promotion_message = true;
      }
      this.mem_no = obj.memberNo || null;

      if (obj.memCreatedShopId) {
        this.memCreatedShopId = obj.memCreatedShopId;
      } else {
        this.memCreatedShopId = '';
      }
      
      if (obj.memJoinDate) {
        this.memberJoinDate = obj.memJoinDate.split('T')[0];
      } else {
        this.memberJoinDate = '';
      }

      if (obj.memberTierExpiryDate) {
        this.memberTierExpiryDate = obj.memberTierExpiryDate.split('T')[0];
      } else {
        this.memberTierExpiryDate = '';
      }

      // Ensure tier change fields are properly formatted if they exist
      if (this.tierChangeTime) {
        this.tierChangeTime = new Date(this.tierChangeTime).toISOString();
      }
      if (this.tierDowngradeDate) {
        this.tierDowngradeDate = new Date(this.tierDowngradeDate).toISOString().split('T')[0];
      }
      if (this.tierUpgradeDate) {
        this.tierUpgradeDate = new Date(this.tierUpgradeDate).toISOString().split('T')[0];
      }

      this.tel_mobile = obj.phone || '';
      if (obj.phone) {
        const digitsOnly = obj.phone.replace(/\D/g, '');
        if (digitsOnly.startsWith('852')){
          this.prefix_mobile = '852';
          this.tel_mobile = digitsOnly.substring(3);
        } else if (digitsOnly.startsWith('853')) {
          this.prefix_mobile = '853';
          this.tel_mobile = digitsOnly.substring(3);
        } else if (digitsOnly.startsWith('86')) {
          this.prefix_mobile = '86';
          this.tel_mobile = digitsOnly.substring(2);
        } else {
          this.prefix_mobile = '852';
          this.tel_mobile = digitsOnly;
        }
      } else {
        this.prefix_mobile = '852';
        this.tel_mobile = '';
      }

      this.memberTypeDesc = obj.memberTypeDesc || '';
      if (this.memberTypeDesc) {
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
        this.prefix = typeMap[this.memberTypeDesc] || 'A';
      } else {
        this.prefix = '';
      }
    }
  }
  // getPrefixFromTypeDesc(typeDesc) {
  //   const typeMap = {
  //     '尊貴會員': 'V',
  //     '黑卡會員': 'T',
  //     '優越會員': 'C'
  //   };
  //   return typeMap[typeDesc] || '';
  // }

  getFamilyNameCharCode() {
    const familyName_arr = this.familyName.trim().split('');
    if (familyName_arr.length === 0) return NaN;
    return familyName_arr[familyName_arr.length - 1].charCodeAt(0);
  }

  getNameCharCode() {
    const name_arr = this.name.trim().split('');
    if (name_arr.length === 0) return NaN;
    return name_arr[name_arr.length - 1].charCodeAt(0);
  }

  /* this should be called before submit new form */
  updatePropsBeforeSubmit() {
    // mem_type_id
    this.mem_type_id = {
      'V': 1,
      'T': 3,
      'C': 13,
      'X': 14
    }[this.prefix] || 0;

    // cname
    const spaceBetweenNames = this.getFamilyNameCharCode() < 127 && this.getNameCharCode() < 127 ? ', ' : '';
    this.cname = this.familyName.trim() + spaceBetweenNames + this.name.trim();

    // birth_year
    if (this.birth_year === '' || this.birth_year === null) this.birth_year = 0;

    // prefix_mobile
    if (this.prefix_mobile === '0000') this.prefix_mobile = '';

    // address
    this.address = this.street.trim() + this.building.trim() + this.buildingNumber.trim() + this.floor.trim() + this.flat.trim();

    // mem_id
    this.mem_id = parseInt(this.mem_id) || null;
  }

  updatePropsBeforeUpdate() {
    // mem_type_id
    this.mem_type_id = {
      'V': 1,
      'T': 3,
      'C': 13,
      'X': 14
    }[this.prefix] || 0;

    // birth_year
    if (this.birth_year === '' || this.birth_year === null) this.birth_year = 0;

    // prefix_mobile
    if (this.prefix_mobile === '0000') this.prefix_mobile = ''; 
  }

}