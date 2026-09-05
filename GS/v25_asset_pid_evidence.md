# V25 Asset/PID Evidence

Ngày: 2026-09-05

## Phoenix

V25 có asset hoàn chỉnh ở `D:\HKV25\HKF_V25_2\datas`:

- `Animation/Phoenix_*.ani`: 12 animation.
- `Bone/BonePhoenix.bon`.
- `Mesh/Body_*Phoenix_*.skin`, `Mesh/Head_*Phoenix_*.skin`: 25 mesh.
- `Texture/*Phoenix*.d2s`: 25 texture.
- `EFFECT/AMD/Pet_Phoenix_*.amd`: effect theo Dark/Fire/Ice/Thunder/Wind.
- `FX/Pet_Phoenix_*.fxm` và `FX/phoenix.fxm`.
- `interface/DATA-old/pet_icon_job4_phoenix.bmp`, `pet_icon_job5_phoenix.bmp`, `pet_phoenix.bmp`.

YBi V25 có KONGFU PID `790100-790103`, nhưng `PublicDB.dbo.TBL_XWWL_KONGFU` chưa có 4 PID này. Asset và KONGFU phải được port cùng một batch; copy asset riêng không làm Phoenix hoạt động.

## Gumiho / BabyGumiho

Asset Gumiho đã được xác định trong patch 2081 trước đó, gồm animation/mesh/texture/icon. KONGFU dự kiến `710200-710203` phải kiểm tra lại trực tiếp từ YBi/DB trước migration. Không dùng tên file để tự sinh PID.

## Tam Vĩ

DB hiện có `700200-700203`, `FLD_JOB=6`. Patch hiện chưa cho thấy bộ mesh riêng chắc chắn của Tam Vĩ. Không thêm asset hoặc đổi job nếu chưa có resource/packet evidence.

## Numeric item assets

V25 có nhiều file `datas/interface/item/<number>.d2s`, ví dụ các nhóm `1008002xxx`, `1008003xxx`, `16905xxx`, `26905xxx`. Các số này có thể là resource/item preview ID và không được mặc định coi là `FLD_PID` DB. Mỗi PID phải được xác minh bằng:

1. record YBi;
2. record `PublicDB.dbo.TBL_XWWL_ITEM`;
3. asset path được executable/resource thực sự gọi;
4. packet/GM add item nếu cần.

## Quy tắc port

- Không copy toàn bộ `datas` V25 vào V24.
- Không nhập toàn bộ các số trong tên file vào DB.
- Không đổi YBi V24 sang layout 876 B.
- Mỗi nhóm asset phải có manifest, hash, source path, target path và rollback list.
