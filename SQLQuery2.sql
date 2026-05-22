-- Önce tabloda ne var görelim
SELECT * FROM Users;

-- Admin yoksa ekle, varsa güncelle
IF NOT EXISTS (SELECT * FROM Users WHERE Email = 'admin@test.com')
BEGIN
    INSERT INTO Users (Email, Sifre, Ad, Soyad) 
    VALUES ('admin@test.com', '$2a$11$JqYG.xLT9zXZ1hU9Qq6QeO8Q8Q8Q8Q8Q8Q8Q8Q8Q8Q8Q8Q8Q8Q', 'Admin', 'User');
    PRINT 'Admin eklendi.';
END
ELSE
BEGIN
    UPDATE Users 
    SET Sifre = '$2a$11$JqYG.xLT9zXZ1hU9Qq6QeO8Q8Q8Q8Q8Q8Q8Q8Q8Q8Q8Q8Q8Q8Q'
    WHERE Email = 'admin@test.com';
    PRINT 'Admin şifresi güncellendi.';
END

-- Sonucu kontrol et
SELECT * FROM Users WHERE Email = 'admin@test.com';