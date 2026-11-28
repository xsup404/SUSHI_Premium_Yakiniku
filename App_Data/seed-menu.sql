SET NAMES utf8mb4;

UPDATE food SET is_stop = 1 WHERE name_th = 'ข้าวหน้าแซลมอน';

INSERT INTO buffet (price, code, name_th, name_en, headline_th)
SELECT 888, '888', 'Premium', 'Premium', 'ซูชิคลาสสิก เนื้อหมู ไก่ และผักย่าง'
WHERE NOT EXISTS (SELECT 1 FROM buffet WHERE price = 888);

INSERT INTO buffet (price, code, name_th, name_en, headline_th)
SELECT 1288, '1288', 'Gold', 'Gold', 'อัปเกรดวากิว A3 และซาชิมิแซลมอน'
WHERE NOT EXISTS (SELECT 1 FROM buffet WHERE price = 1288);

INSERT INTO buffet (price, code, name_th, name_en, headline_th)
SELECT 1688, '1688', 'Platinum', 'Platinum', 'ซีฟู้ดพรีเมียม กุ้ง หอยเชลล์ วากิว A4'
WHERE NOT EXISTS (SELECT 1 FROM buffet WHERE price = 1688);

INSERT INTO buffet (price, code, name_th, name_en, headline_th)
SELECT 2188, '2188', 'Black Label', 'Black Label', 'วากิว A5 อูนิ — แถมซูชิอุนิ 1 คำ'
WHERE NOT EXISTS (SELECT 1 FROM buffet WHERE price = 2188);

INSERT INTO buffet (price, code, name_th, name_en, headline_th)
SELECT 3588, '3588', 'Diamond', 'Diamond', 'แพ็กเกจสูงสุด — แถมขาปูทาราบะ'
WHERE NOT EXISTS (SELECT 1 FROM buffet WHERE price = 3588);

INSERT INTO buffet_text (tier_price, sort_no, perk_th)
SELECT 888, 1, 'ซูชิและมากิคัดสรร' WHERE NOT EXISTS (SELECT 1 FROM buffet_text WHERE tier_price = 888 AND perk_th = 'ซูชิและมากิคัดสรร');
INSERT INTO buffet_text (tier_price, sort_no, perk_th)
SELECT 888, 2, 'ยากินิกุหมูคุโรบูตะ' WHERE NOT EXISTS (SELECT 1 FROM buffet_text WHERE tier_price = 888 AND perk_th = 'ยากินิกุหมูคุโรบูตะ');
INSERT INTO buffet_text (tier_price, sort_no, perk_th)
SELECT 888, 3, 'น้ำซุปมิโซะไม่จำกัด' WHERE NOT EXISTS (SELECT 1 FROM buffet_text WHERE tier_price = 888 AND perk_th = 'น้ำซุปมิโซะไม่จำกัด');
INSERT INTO buffet_text (tier_price, sort_no, perk_th)
SELECT 888, 4, 'ไอศกรีมชาเขียว' WHERE NOT EXISTS (SELECT 1 FROM buffet_text WHERE tier_price = 888 AND perk_th = 'ไอศกรีมชาเขียว');

INSERT INTO buffet_text (tier_price, sort_no, perk_th)
SELECT 1288, 1, 'รวมทุกรายการ 888' WHERE NOT EXISTS (SELECT 1 FROM buffet_text WHERE tier_price = 1288 AND perk_th = 'รวมทุกรายการ 888');
INSERT INTO buffet_text (tier_price, sort_no, perk_th)
SELECT 1288, 2, 'วากิว A3 เซอร์ลอยน์' WHERE NOT EXISTS (SELECT 1 FROM buffet_text WHERE tier_price = 1288 AND perk_th = 'วากิว A3 เซอร์ลอยน์');
INSERT INTO buffet_text (tier_price, sort_no, perk_th)
SELECT 1288, 3, 'ซาชิมิแซลมอนนอร์เวย์' WHERE NOT EXISTS (SELECT 1 FROM buffet_text WHERE tier_price = 1288 AND perk_th = 'ซาชิมิแซลมอนนอร์เวย์');
INSERT INTO buffet_text (tier_price, sort_no, perk_th)
SELECT 1288, 4, 'เกี๊ยวซ่ากุ้ง' WHERE NOT EXISTS (SELECT 1 FROM buffet_text WHERE tier_price = 1288 AND perk_th = 'เกี๊ยวซ่ากุ้ง');

INSERT INTO buffet_text (tier_price, sort_no, perk_th)
SELECT 1688, 1, 'รวมทุกรายการ 1,288' WHERE NOT EXISTS (SELECT 1 FROM buffet_text WHERE tier_price = 1688 AND perk_th = 'รวมทุกรายการ 1,288');
INSERT INTO buffet_text (tier_price, sort_no, perk_th)
SELECT 1688, 2, 'วากิว A4 ริบอาย' WHERE NOT EXISTS (SELECT 1 FROM buffet_text WHERE tier_price = 1688 AND perk_th = 'วากิว A4 ริบอาย');
INSERT INTO buffet_text (tier_price, sort_no, perk_th)
SELECT 1688, 3, 'หอยเชลล์ฮอกไกโด' WHERE NOT EXISTS (SELECT 1 FROM buffet_text WHERE tier_price = 1688 AND perk_th = 'หอยเชลล์ฮอกไกโด');
INSERT INTO buffet_text (tier_price, sort_no, perk_th)
SELECT 1688, 4, 'กุ้งแม่น้ำย่างซอสเนย' WHERE NOT EXISTS (SELECT 1 FROM buffet_text WHERE tier_price = 1688 AND perk_th = 'กุ้งแม่น้ำย่างซอสเนย');

INSERT INTO buffet_text (tier_price, sort_no, perk_th)
SELECT 2188, 1, 'รวมทุกรายการ 1,688' WHERE NOT EXISTS (SELECT 1 FROM buffet_text WHERE tier_price = 2188 AND perk_th = 'รวมทุกรายการ 1,688');
INSERT INTO buffet_text (tier_price, sort_no, perk_th)
SELECT 2188, 2, 'วากิว A5 ริบอาย' WHERE NOT EXISTS (SELECT 1 FROM buffet_text WHERE tier_price = 2188 AND perk_th = 'วากิว A5 ริบอาย');
INSERT INTO buffet_text (tier_price, sort_no, perk_th)
SELECT 2188, 3, 'อูนิฮอกไกโด' WHERE NOT EXISTS (SELECT 1 FROM buffet_text WHERE tier_price = 2188 AND perk_th = 'อูนิฮอกไกโด');
INSERT INTO buffet_text (tier_price, sort_no, perk_th)
SELECT 2188, 4, '[ของแถมฟรี] ซูชิอุนิ 1 คำ เมื่อสั่ง A5' WHERE NOT EXISTS (SELECT 1 FROM buffet_text WHERE tier_price = 2188 AND sort_no = 4);

INSERT INTO buffet_text (tier_price, sort_no, perk_th)
SELECT 3588, 1, 'รวมทุกเมนูในร้าน' WHERE NOT EXISTS (SELECT 1 FROM buffet_text WHERE tier_price = 3588 AND perk_th = 'รวมทุกเมนูในร้าน');
INSERT INTO buffet_text (tier_price, sort_no, perk_th)
SELECT 3588, 2, 'วากิว A5 + อูนิไม่จำกัดในรอบ' WHERE NOT EXISTS (SELECT 1 FROM buffet_text WHERE tier_price = 3588 AND perk_th = 'วากิว A5 + อูนิไม่จำกัดในรอบ');
INSERT INTO buffet_text (tier_price, sort_no, perk_th)
SELECT 3588, 3, '[ของแถมฟรี] ขาปูทาราบะ 2 เสิร์ฟ/คน' WHERE NOT EXISTS (SELECT 1 FROM buffet_text WHERE tier_price = 3588 AND sort_no = 3);
INSERT INTO buffet_text (tier_price, sort_no, perk_th)
SELECT 3588, 4, 'ซาเกะพรีเมียม 1 ขวด/โต๊ะ' WHERE NOT EXISTS (SELECT 1 FROM buffet_text WHERE tier_price = 3588 AND perk_th = 'ซาเกะพรีเมียม 1 ขวด/โต๊ะ');

INSERT INTO food (name_th, name_en, category, description_th, buffet_from, single_price, image_url, is_a5_wagyu, is_free, is_drink, is_empty, is_stop)
SELECT 'ซูชิแซลมอน', 'Salmon Nigiri', 'ซูชิ', 'แซลมอนนอร์เวย์หั่นหนา ข้าวญี่ปุ่นปรุงซอส', 888, 89, 'https://images.unsplash.com/photo-1579584425555-c3ce17fd4351?auto=format&fit=crop&w=1200&q=80', 0, 0, 0, 0, 0
WHERE NOT EXISTS (SELECT 1 FROM food WHERE name_th = 'ซูชิแซลมอน');

INSERT INTO food (name_th, name_en, category, description_th, buffet_from, single_price, image_url, is_a5_wagyu, is_free, is_drink, is_empty, is_stop)
SELECT 'มากิอโวคาโด', 'Avocado Maki', 'ซูชิ', 'มากิผักสด โรยงาขาว', 888, 79, 'https://images.unsplash.com/photo-1579584425555-c3ce17fd4351?auto=format&fit=crop&w=1200&q=80', 0, 0, 0, 0, 0
WHERE NOT EXISTS (SELECT 1 FROM food WHERE name_th = 'มากิอโวคาโด');

INSERT INTO food (name_th, name_en, category, description_th, buffet_from, single_price, image_url, is_a5_wagyu, is_free, is_drink, is_empty, is_stop)
SELECT 'ซาชิมิแซลมอน', 'Salmon Sashimi', 'ซาชิมิ', 'ซาชิมิ 5 ชิ้น เสิร์ฟวาซาบิสด', 1288, 259, 'https://images.unsplash.com/photo-1583623025817-d180a2221d0a?auto=format&fit=crop&w=1200&q=80', 0, 0, 0, 0, 0
WHERE NOT EXISTS (SELECT 1 FROM food WHERE name_th = 'ซาชิมิแซลมอน');

INSERT INTO food (name_th, name_en, category, description_th, buffet_from, single_price, image_url, is_a5_wagyu, is_free, is_drink, is_empty, is_stop)
SELECT 'หมูคุโรบูตะย่าง', 'Kurobuta', 'ยากินิกุ', 'สามชั้นคุโรบูตะ ซอสย่างต้นตำรับ', 888, 189, 'https://images.unsplash.com/photo-1606491956689-2ea866880c84?auto=format&fit=crop&w=1200&q=80', 0, 0, 0, 0, 0
WHERE NOT EXISTS (SELECT 1 FROM food WHERE name_th = 'หมูคุโรบูตะย่าง');

INSERT INTO food (name_th, name_en, category, description_th, buffet_from, single_price, image_url, is_a5_wagyu, is_free, is_drink, is_empty, is_stop)
SELECT 'ไก่เทริยากิ', 'Teriyaki Chicken', 'ยากินิกุ', 'สะโพกไก่ซอสเทริยากิหวานกลม', 888, 149, 'https://images.unsplash.com/photo-1606491956689-2ea866880c84?auto=format&fit=crop&w=1200&q=80', 0, 0, 0, 0, 0
WHERE NOT EXISTS (SELECT 1 FROM food WHERE name_th = 'ไก่เทริยากิ');

INSERT INTO food (name_th, name_en, category, description_th, buffet_from, single_price, image_url, is_a5_wagyu, is_free, is_drink, is_empty, is_stop)
SELECT 'วากิว A3 เซอร์ลอยน์', 'A3 Sirloin', 'ยากินิกุ', 'วากิว A3 ลายหินอ่อน ย่างบนเตาถ่าน', 1288, 690, 'https://images.unsplash.com/photo-1558030006-450675393462?auto=format&fit=crop&w=1200&q=80', 0, 0, 0, 0, 0
WHERE NOT EXISTS (SELECT 1 FROM food WHERE name_th = 'วากิว A3 เซอร์ลอยน์');

INSERT INTO food (name_th, name_en, category, description_th, buffet_from, single_price, image_url, is_a5_wagyu, is_free, is_drink, is_empty, is_stop)
SELECT 'กุ้งแม่น้ำซอสเนย', 'River Prawn', 'ซีฟู้ด', 'กุ้งแม่น้ำไซส์พรีเมียม เนยกระเทียม', 1688, 420, 'https://images.unsplash.com/photo-1559339352-11d035aa65de?auto=format&fit=crop&w=1200&q=80', 0, 0, 0, 0, 0
WHERE NOT EXISTS (SELECT 1 FROM food WHERE name_th = 'กุ้งแม่น้ำซอสเนย');

INSERT INTO food (name_th, name_en, category, description_th, buffet_from, single_price, image_url, is_a5_wagyu, is_free, is_drink, is_empty, is_stop)
SELECT 'หอยเชลล์ฮอกไกโด', 'Hokkaido Scallop', 'ซีฟู้ด', 'เชลล์หวาน ย่างเกลือเคียวโตะ', 1688, 390, 'https://images.unsplash.com/photo-1583623025817-d180a2221d0a?auto=format&fit=crop&w=1200&q=80', 0, 0, 0, 0, 0
WHERE NOT EXISTS (SELECT 1 FROM food WHERE name_th = 'หอยเชลล์ฮอกไกโด');

INSERT INTO food (name_th, name_en, category, description_th, buffet_from, single_price, image_url, is_a5_wagyu, is_free, is_drink, is_empty, is_stop)
SELECT 'วากิว A4 ริบอาย', 'A4 Ribeye', 'ยากินิกุ', 'ริบอาย A4 หนา 8 มม.', 1688, 980, 'https://images.unsplash.com/photo-1558030006-450675393462?auto=format&fit=crop&w=1200&q=80', 0, 0, 0, 0, 0
WHERE NOT EXISTS (SELECT 1 FROM food WHERE name_th = 'วากิว A4 ริบอาย');

INSERT INTO food (name_th, name_en, category, description_th, buffet_from, single_price, image_url, is_a5_wagyu, is_free, is_drink, is_empty, is_stop)
SELECT 'อูนิฮอกไกโด', 'Hokkaido Uni', 'ซาชิมิ', 'อูนิสดกล่องไม้ เสิร์ฟเป็นคำ', 2188, 650, 'https://images.unsplash.com/photo-1534482421-64566f976cfa?auto=format&fit=crop&w=1200&q=80', 0, 0, 0, 0, 0
WHERE NOT EXISTS (SELECT 1 FROM food WHERE name_th = 'อูนิฮอกไกโด');

INSERT INTO food (name_th, name_en, category, description_th, buffet_from, single_price, image_url, is_a5_wagyu, is_free, is_drink, is_empty, is_stop)
SELECT 'ซูชิอุนิ 1 คำ', 'Uni Sushi', 'ซูชิ', 'ของแถมฟรีเมื่อสั่งวากิว A5', 2188, 0, 'https://images.unsplash.com/photo-1534482421-64566f976cfa?auto=format&fit=crop&w=1200&q=80', 0, 1, 0, 0, 0
WHERE NOT EXISTS (SELECT 1 FROM food WHERE name_th = 'ซูชิอุนิ 1 คำ');

INSERT INTO food (name_th, name_en, category, description_th, buffet_from, single_price, image_url, is_a5_wagyu, is_free, is_drink, is_empty, is_stop)
SELECT 'วากิว A5 ริบอาย', 'A5 Ribeye', 'ยากินิกุ', 'วากิว A5 เกรดสูงสุด — แถมซูชิอุนิ 1 คำ', 2188, 1890, 'https://images.unsplash.com/photo-1558030006-450675393462?auto=format&fit=crop&w=1200&q=80', 1, 0, 0, 0, 0
WHERE NOT EXISTS (SELECT 1 FROM food WHERE name_th = 'วากิว A5 ริบอาย');

INSERT INTO food (name_th, name_en, category, description_th, buffet_from, single_price, image_url, is_a5_wagyu, is_free, is_drink, is_empty, is_stop)
SELECT 'ทูน่าโอโทโร่', 'Otoro', 'ซาชิมิ', 'เนื้อท้องทูน่าไขมันสูง', 2188, 720, 'https://images.unsplash.com/photo-1583623025817-d180a2221d0a?auto=format&fit=crop&w=1200&q=80', 0, 0, 0, 0, 0
WHERE NOT EXISTS (SELECT 1 FROM food WHERE name_th = 'ทูน่าโอโทโร่');

INSERT INTO food (name_th, name_en, category, description_th, buffet_from, single_price, image_url, is_a5_wagyu, is_free, is_drink, is_empty, is_stop)
SELECT 'ขาปูทาราบะ', 'Tarabagani', 'ซีฟู้ด', 'ของแถมแพ็กเกจ 3,588 — 2 เสิร์ฟต่อคน', 3588, 1290, 'https://images.unsplash.com/photo-1559339352-11d035aa65de?auto=format&fit=crop&w=1200&q=80', 0, 1, 0, 0, 0
WHERE NOT EXISTS (SELECT 1 FROM food WHERE name_th = 'ขาปูทาราบะ');

INSERT INTO food (name_th, name_en, category, description_th, buffet_from, single_price, image_url, is_a5_wagyu, is_free, is_drink, is_empty, is_stop)
SELECT 'อิคุระดอน', 'Ikura Don', 'ซูชิ', 'ไข่แซลมอนบนข้าวซูชิ', 3588, 490, 'https://images.unsplash.com/photo-1579584425555-c3ce17fd4351?auto=format&fit=crop&w=1200&q=80', 0, 0, 0, 0, 0
WHERE NOT EXISTS (SELECT 1 FROM food WHERE name_th = 'อิคุระดอน');

INSERT INTO food (name_th, name_en, category, description_th, buffet_from, single_price, image_url, is_a5_wagyu, is_free, is_drink, is_empty, is_stop)
SELECT 'ซาเกะจุนไมไดกิงโจ', 'Junmai Daiginjo', 'เครื่องดื่ม', 'เครื่องดื่มแยกจากบุฟเฟต์ — คิดราคาอาลาคาร์ต', 3588, 890, 'https://images.unsplash.com/photo-1514362545857-3bc16c4c7d1b?auto=format&fit=crop&w=1200&q=80', 0, 0, 1, 0, 0
WHERE NOT EXISTS (SELECT 1 FROM food WHERE name_th = 'ซาเกะจุนไมไดกิงโจ');

INSERT INTO food (name_th, name_en, category, description_th, buffet_from, single_price, image_url, is_a5_wagyu, is_free, is_drink, is_empty, is_stop)
SELECT 'ชาเขียวโฮจิฉะ', 'Hojicha', 'เครื่องดื่ม', 'เครื่องดื่มแยกจากบุฟเฟต์ — คิดราคาอาลาคาร์ต', 888, 69, 'https://images.unsplash.com/photo-1514362545857-3bc16c4c7d1b?auto=format&fit=crop&w=1200&q=80', 0, 0, 1, 0, 0
WHERE NOT EXISTS (SELECT 1 FROM food WHERE name_th = 'ชาเขียวโฮจิฉะ');

INSERT INTO food (name_th, name_en, category, description_th, buffet_from, single_price, image_url, is_a5_wagyu, is_free, is_drink, is_empty, is_stop)
SELECT 'ไอศกรีมชาเขียว', 'Matcha Ice Cream', 'ของหวาน', 'ไอศกรีมมัทฉะเกียวโตะ', 888, 89, 'https://images.unsplash.com/photo-1563805042-7684c019e1cb?auto=format&fit=crop&w=1200&q=80', 0, 0, 0, 0, 0
WHERE NOT EXISTS (SELECT 1 FROM food WHERE name_th = 'ไอศกรีมชาเขียว');

INSERT INTO food (name_th, name_en, category, description_th, buffet_from, single_price, image_url, is_a5_wagyu, is_free, is_drink, is_empty, is_stop)
SELECT 'โมจิไอศกรีม', 'Mochi Ice', 'ของหวาน', 'โมจิไส้ไอศกรีม 3 ลูก', 1288, 129, 'https://images.unsplash.com/photo-1563805042-7684c019e1cb?auto=format&fit=crop&w=1200&q=80', 0, 0, 0, 0, 0
WHERE NOT EXISTS (SELECT 1 FROM food WHERE name_th = 'โมจิไอศกรีม');

INSERT INTO food (name_th, name_en, category, description_th, buffet_from, single_price, image_url, is_a5_wagyu, is_free, is_drink, is_empty, is_stop)
SELECT 'สลัดวากาเมะ', 'Wakame Salad', 'ซูชิ', 'สาหร่ายวากาเมะงาคั่ว', 888, 99, 'https://images.unsplash.com/photo-1579584425555-c3ce17fd4351?auto=format&fit=crop&w=1200&q=80', 0, 0, 0, 0, 0
WHERE NOT EXISTS (SELECT 1 FROM food WHERE name_th = 'สลัดวากาเมะ');

INSERT INTO promo (badge_th, title_th, condition_th, icon, active)
SELECT 'สมาชิก', 'ส่วนลดวันเกิดสมาชิก 5%', 'ลด 5% จากยอดอาหาร ต้องแสดงบัตรประชาชนในเดือนเกิด และสมัครสมาชิกหน้าร้าน', 'cake', 1
WHERE NOT EXISTS (SELECT 1 FROM promo WHERE title_th = 'ส่วนลดวันเกิดสมาชิก 5%');

INSERT INTO promo (badge_th, title_th, condition_th, icon, active)
SELECT 'เฮลท์ตี้', 'ส่วนลดวิ่ง 5 กม. 100 บาท', 'แสดงหลักฐานวิ่งครบ 5 กม. ในวันเดียวกัน ลดทันที 100 บาท ต่อบิล', 'person-standing', 1
WHERE NOT EXISTS (SELECT 1 FROM promo WHERE title_th = 'ส่วนลดวิ่ง 5 กม. 100 บาท');

INSERT INTO promo (badge_th, title_th, condition_th, icon, active)
SELECT 'เด็ก', 'เด็กอายุไม่เกิน 12 ปี ทานครึ่งราคา', 'บุฟเฟต์คิด 50% ของแพ็กเกจผู้ใหญ่ ต้องแจ้งอายุตอนเปิดโต๊ะ', 'baby', 1
WHERE NOT EXISTS (SELECT 1 FROM promo WHERE title_th = 'เด็กอายุไม่เกิน 12 ปี ทานครึ่งราคา');

INSERT INTO promo (badge_th, title_th, condition_th, icon, active)
SELECT 'พรีเมียม', 'แพ็กเกจ 3,588 แถมขาปูทาราบะ', 'ทุกที่นั่งแพ็กเกจเอ็มเพอเรอร์ได้รับขาปูทาราบะ 2 เสิร์ฟต่อคน', 'crown', 1
WHERE NOT EXISTS (SELECT 1 FROM promo WHERE title_th = 'แพ็กเกจ 3,588 แถมขาปูทาราบะ');

INSERT INTO promo (badge_th, title_th, condition_th, icon, active)
SELECT 'วากิว', 'สั่งวากิว A5 แถมซูชิอุนิ 1 คำ', 'ทุกครั้งที่สั่งวากิว A5 ได้ซูชิอุนิ 1 คำ ราคา 0 บาท', 'sparkles', 1
WHERE NOT EXISTS (SELECT 1 FROM promo WHERE title_th = 'สั่งวากิว A5 แถมซูชิอุนิ 1 คำ');
