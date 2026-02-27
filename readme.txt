As discussed, you requested to update the options in “店鋪專用” and want to retrieve the corresponding option of each new member from the database. Since program change is required, it will take time implement the changes. I will let you know when the program is ready.

Proposed options:
優越會員：員工試用AI問診機
優越會員：AI問診機
優越會員：單一消費滿港幣/澳門幣$500 之發票 或 中醫診症顧客
尊貴會員：單一消費滿港幣/澳門幣$1,500之發票
黑卡會員：單一消費或一年內累積滿港幣/澳門幣$30,000之發票



=======================
build test and prod on 3-3-25

=======================

Would like your help to update the consent part in online form, 

Now:
 

Revise: 
 本人希望接收由位元堂的關聯公司及營銷合作伙伴發放的新聞、更新和優惠等資訊，詳情載於上述個人資料收集的聲明及目的。
 訊息 (社交媒體通訊軟件/電話短訊)         電郵       電話
        (pre-ticked with smaller font size)

build test and prod 7-3-2025

=======================

rollback consent part 
And once Emarsys Phase 2 loyalty ready in Sep/Oct, the opt in button for 訊息, 電話, 電郵 could be unticked separately. 

build test and prod 12-3-2025

=======================
update 尊貴會員：單一消費滿港幣/澳門幣$1,500之發票
to 
尊貴會員：單一消費或一年內累積滿港幣/澳門幣$10,000之發票

build test and prod 17-3-2025
=======================
allow to input WYT-12345 in staff 
allow to input MAC-12345 in staff code

=======================

2025-03-25
add insert_inv_type_others list in frontend, file "insert_inv_type.csv" is required to place at root folder.
format is
startDate,endDate,name
e.g. 
2025-01-01,2025-03-31,其他





