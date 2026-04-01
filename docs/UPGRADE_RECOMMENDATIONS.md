# De Xuat Nang Cap He Thong WebFilm

Tai lieu nay tong hop cac de xuat nang cap tiep theo cho du an sau khi da hoan thanh phan lon checklist UI. Muc tieu la chuyen he thong tu muc "MVP co giao dien tot" sang muc "san sang van hanh va de mo rong".

## 1. Chuc nang con thieu can uu tien

### 1.1 Watchlist / Bookmark thuc su

Hien tai day la khoang trong ro nhat tren checklist UI. Can bo sung mot man hinh watchlist rieng thay vi tai su dung trang category.

De xuat:
- Tao trang `My Watchlist` rieng cho nguoi dung
- Ho tro xoa nhanh khoi danh sach
- Ho tro sap xep theo moi them, moi cap nhat, ten phim
- Ho tro loc theo the loai, quoc gia, trang thai
- Hien thi empty state dung nghia khi chua co bookmark

Gia tri:
- Tang kha nang quay lai cua nguoi dung
- Tao trai nghiem theo doi phim ro rang hon
- Giai quyet muc P0 con lai trong UI checklist

### 1.2 Continue Watching va Watch History theo tai khoan

Hien tai lich su xem va continue watching dang dua vao `localStorage`, dieu nay khien du lieu mat khi doi thiet bi hoac xoa trinh duyet.

De xuat:
- Tao bang luu lich su xem trong database
- Dong bo theo `UserId`
- Luu tap dang xem, thoi diem cap nhat, thoi luong da xem
- Ho tro resume dung vi tri dang do

Gia tri:
- Tao trai nghiem xem lien mach tren nhieu thiet bi
- Tang kha nang quay lai xem tiep
- Dat nen tang cho goi y noi dung theo hanh vi

### 1.3 Watch Progress day du

Ngoai lich su xem, he thong nen co "tien do xem" dung nghia.

De xuat:
- Luu `CurrentTime`, `Duration`, `% watched`
- Danh dau "Da xem xong" khi vuot nguong phan tram
- Hien thi progress bar tren card phim trong watchlist, profile, home
- Tach "dang xem", "sap xem xong", "da xem"

Gia tri:
- UX tot hon dang ke
- Phu hop voi mot nen tang xem phim thuc te

## 2. Nang cap backend can lam tiep

### 2.1 Hoan tat refactor AuthController

Checklist backend van con muc refactor `AuthController` de dung `ICurrentUserService` o cac cho phu hop.

De xuat:
- Chuan hoa cach lay user hien tai
- Tach bot logic khoi controller neu dang bi don vao controller
- Dam bao logout dung `POST` va co antiforgery
- Ra soat lai magic link flow, validate va bao mat

Gia tri:
- Controller gon hon, de test hon
- Giam rui ro bao mat va regression

### 2.2 API / service contract cho cac tinh nang user-facing

Neu sau nay muon phat trien frontend tach rieng, mobile app, hoac admin nang cao, can co cac contract ro rang hon.

De xuat:
- Chuan hoa service cho bookmark
- Chuan hoa service cho lich su xem
- Chuan hoa service cho watch progress
- Xem xet them endpoint API cho cac tinh nang nay

Gia tri:
- De mo rong he thong
- Giam viec nhung logic truc tiep vao controller/view

## 3. Cai tien tim kiem va goi y

### 3.1 Nang cap search

Tim kiem hien tai nen duoc nang cap them de cho cam giac "thong minh" hon.

De xuat:
- Co ranking uu tien phim khop ten chinh xac
- Ho tro matching gan dung
- Ghi nhan tu khoa pho bien
- Co debounce va thong diep huong dan tot hon
- Co trang ket qua tim kiem day du hon neu can

### 3.2 Nang cap recommendation

Section phim lien quan va de xuat hien tai da dung duoc, nhung van o muc heuristic don gian.

De xuat:
- Ket hop the loai, quoc gia, nam, muc do pho bien
- Uu tien du lieu hanh vi nguoi dung neu da co lich su xem
- Tao logic "vi ban da xem..."

Gia tri:
- Tang kha nang kham pha noi dung
- Tang session duration

## 4. Nang cap admin va van hanh

### 4.1 CRUD episode day du hon

Hien tai can xem tiep phan quan ly tap phim de van hanh thuan tien hon.

De xuat:
- Man danh sach tap theo phim
- Sua / xoa / sap xep thu tu tap
- Kiem tra link stream, thumbnail, subtitle
- Validation ro rang hon cho du lieu dau vao

### 4.2 Logging va theo doi loi

De dua len muc production, can nhin thay he thong dang gap van de gi.

De xuat:
- Them logging co cau truc
- Ghi nhan loi cac thao tac quan trong
- Ghi nhan su kien nhu login, tao phim, sua phim, xoa phim
- Xem xet dashboard log hoac file log tach biet

### 4.3 Bao ve thao tac nhay cam

De xuat:
- Xac nhan them voi cac thao tac xoa
- Audit trail cho admin action
- Role / permission chi tiet hon neu du an mo rong

## 5. Nang cap chat luong san pham

### 5.1 Bo sung test tu dong

Day la khoang trong lon neu du an con tiep tuc phat trien.

De xuat:
- Unit test cho service loc phim, discovery, auth helper
- Integration test cho controller chinh
- Test cho cac flow quan trong: login, bookmark, filter, watch history

Gia tri:
- Giam loi vo tinh khi refactor
- Tang toc do phat trien lau dai

### 5.2 Chuan hoa encoding va noi dung giao dien

Mot so view cu va chuoi van ban van co nguy co loi dau / loi ma hoa.

De xuat:
- Ra soat lai toan bo file `.cshtml`, `.cs`, `.md`
- Chuan hoa UTF-8 dong nhat
- Dong bo thong diep UI theo cung mot giong van

### 5.3 Chuan hoa component dung chung

De xuat:
- Tach them partial / helper cho empty state, toast, badge, page header, admin section
- Giam lap lai markup
- De maintain hon khi doi style

## 6. Huong phat trien de xuat theo giai doan

### Giai doan 1: Hoan thien MVP

- Lam man watchlist rieng
- Dong bo continue watching / history theo tai khoan
- Hoan tat refactor auth con thieu
- Mo rong CRUD episode

### Giai doan 2: San sang production

- Them watch progress day du
- Logging, audit, validation chat hon
- Bo sung test tu dong
- Chuan hoa encoding va thong diep UI

### Giai doan 3: Tang truong va ca nhan hoa

- Nang cap recommendation
- Nang cap search ranking
- Them thong ke hanh vi nguoi dung
- Chuan bi API cho mobile / frontend tach rieng

## 7. Uu tien khuyen nghi

Neu chi duoc chon 3 viec de lam tiep ngay, nen uu tien:

1. Watchlist rieng + bookmark flow day du
2. Watch history / continue watching luu theo tai khoan
3. Hoan tat refactor auth va bo sung test cho cac flow chinh

Ba huong nay vua bo sung gia tri cho nguoi dung, vua giam no ky thuat cho he thong.
