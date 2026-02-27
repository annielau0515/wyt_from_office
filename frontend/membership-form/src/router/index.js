import { createRouter, createWebHistory } from 'vue-router'
import HomeView from '../views/HomeView.vue'
import axiosClient from './axios.js';

const DEFAULT_TITLE = "位元堂會員系統";

const routes = [
  {
    path: '/',
    name: 'home',
    component: HomeView,
    // meta: { requiresAuth: true }
  },
  { 
    path: '/form', 
    name: 'newForm', 
    component: () => import('@/views/NewFormView.vue'), 
    meta: { title: '位元殿堂 (會員申請表格)' } 
  },
  { 
    path: '/Tcmform', 
    name: 'newTcmForm', 
    component: () => import('@/views/NewTcmFormView.vue'), 
    meta: { title: '位元殿堂 (星科病人會員申請表格)' } 
  },
  { 
    path: '/Iposform', 
    name: 'newIPOSForm', 
    component: () => import('@/views/NewIPOSFormView.vue'), 
    meta: { title: '位元殿堂 (IPOS舊會員申請表格)' } 
  },
  { 
    path: '/update-form', 
    name: 'updateForm', 
    component: () => import('@/views/UpdateFormView.vue'), 
    meta: { title: '位元殿堂 (會員更改資料)' } 
  },
  { 
    path: '/new-member-history',
    name: 'newMemberHistory', 
    component: () => import('@/views/NewMemberHistoryView.vue'), 
    meta: { title: '位元殿堂 (會員申請紀錄)'} 
  }
]

const router = createRouter({
  history: createWebHistory(process.env.BASE_URL),
  routes,
  // eslint-disable-next-line
  scrollBehavior(to, from, savedPosition) {
    // always scroll to top
    return { top: 0 }
  },
})

// router.beforeEach(async (to, from, next) => {
//   document.title = to.meta.title || DEFAULT_TITLE;
//   if (to.meta.requiresAuth) {
//     try {
//       await axiosClient.get('/Auth/check');
//       next();
//     } catch (error) {
//       if (error.response?.status === 401) {
//         console.log('Authentication required - browser will show dialog');
//         next();
//       } else if (error.code === 'ERR_NETWORK') {
//         console.error('Network error - check if backend is running on port 7114');
//         // Continue anyway - might be development environment
//         next();
//       } else {
//         console.error('Authentication check failed:', error);
//         next('/');
//       }
//     }
//   } else {
//     next();
//   }
// });

router.beforeEach(async (to, from, next) => {
  try {
    const response = await axiosClient.get('/Auth/check');
    console.log("Logged in as:", response.data.name);
    next();
  } catch (error) {
    console.error("Unauthorized");
    alert("⚠️ 您沒有權限使用此系統，請聯絡系統管理員加入授權名單。");
    next(false); // stop navigation
  }
});

router.afterEach((to /*, from*/) => {
  document.title = to.meta.title || DEFAULT_TITLE;
});

export default router
