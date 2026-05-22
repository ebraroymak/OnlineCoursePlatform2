-- Önce admin var mı kontrol et
SELECT * FROM Users WHERE Email = 'admin@test.com';

-- Admin varsa şifresini güncelle
UPDATE Users 
SET Sifre = '$2a$11$JqYG.xLT9zXZ1hU9Qq6QeO8Q8Q8Q8Q8Q8Q8Q8Q8Q8Q8Q8Q8Q8Q'
WHERE Email = 'admin@test.com';

-- Güncelleme oldu mu kontrol et
SELECT * FROM Users WHERE Email = 'admin@test.com';
