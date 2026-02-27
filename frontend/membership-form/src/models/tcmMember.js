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

  insertSource = '';
  updateSource = '';
  updStaffId = '';
  other_prefix = '';

  // // for Emarsys Contact
  // memberTypeDesc = '';
  // memBodDay = '';
  // memBodMonth = '';
  // memBodYear = '';
  // memCreatedShopId = '';
  // memStatusId = '';
  // mobileSmsOptIn = '';
  // optIn = '';
  // phoneCallFlag = '';
  // district = '';
  // region = '';

  constructor(obj) {
    Object.assign(this, obj);
    if (obj) {
      this.cname = obj.ChineseName || '';
      this.sex_id = obj.Sex == 'M' ? '1' : '2' || '';     
      this.birth_month = parseInt(obj.Birthday.split('-')[1] || '');
      this.birth_year = obj.Birthday.split('-')[0] || '';

      const age = new Date().getFullYear() - this.birth_year;
      if (age >= 69) this.age_range_id = 6;
        else if (age >= 59) this.age_range_id = 5;
        else if (age >= 49) this.age_range_id = 4;
        else if (age >= 39) this.age_range_id = 3;
        else if (age >= 29) this.age_range_id = 2;
        else if (age >= 18) this.age_range_id = 1;
        else {
          this.age_range_id = 0;
        }
      
      this.region_id = obj.region || '';
      this.Email = obj.Email || '';
      this.address = obj.MailingAddress || '';
      this.crt_shopid = obj.Warehouse || '';
      this.upd_shopid = obj.Warehouse || '';
      this.promotion_message = obj.VIPID == 'Y' ? true : false;
      this.mobileSmsOptIn = obj.IsSMS == 'Y' ? true : false;
      this.promotion_message_email = obj.IsEmail == 'Y' ? true : false;
      this.phoneCallFlag = obj.IsTel == 'Y' ? true : false;
      // this.mem_no = obj.memberNo || '';

      this.tel_mobile = obj.ContactTel || '';
      if (obj.ContactTel) {
        const digitsOnly = obj.ContactTel.replace(/\D/g, '');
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
    }
  }
  getPrefixFromTypeDesc(typeDesc) {
    const typeMap = {
      '一般會員': 'A',
      '尊貴會員': 'V',
      '黑咭會員': 'T',
      '優越會員': 'C',
      '至尊會員': 'X'
    };
    return typeMap[typeDesc] || '';
  }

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