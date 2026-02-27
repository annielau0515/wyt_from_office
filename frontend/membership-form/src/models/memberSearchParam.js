// export default class MemberSearchParam {
//   tel_mobile = '';
//   mem_no = '';
//   cname = '';
//   ename = '';
//   hkid = '';
//   tel_home = '';
//   email = '';

//   constructor(obj) {
//     Object.assign(this, obj);
//   }
// }
export default class MemberSearchParam {
  phone = '';       // was tel_mobile
  memberNo = '';    // was mem_no
  chineseName = ''; // was cname
  
  constructor(obj) {
    Object.assign(this, obj);
  }
}