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
export default class TcmSearchParam {
  ContactTel = '';       // was tel_mobile
  CustomerID = '';    // was mem_no
  ChineseName = ''; // was cname
  IDNo = ''; // was hkid
  
  constructor(obj) {
    Object.assign(this, obj);
  }
}