-- =============================================
-- HMS Simplified Database - Windows Forms Version
-- 3 Roles: Admin, Doctor, Patient
-- =============================================

CREATE DATABASE IF NOT EXISTS `hms_winforms` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE `hms_winforms`;

-- 1. Admin
CREATE TABLE IF NOT EXISTS `admins` (
    `id` INT AUTO_INCREMENT PRIMARY KEY,
    `username` VARCHAR(100) NOT NULL,
    `password` VARCHAR(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 2. Specializations
CREATE TABLE IF NOT EXISTS `specializations` (
    `id` INT AUTO_INCREMENT PRIMARY KEY,
    `name` VARCHAR(200) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 3. Doctors
CREATE TABLE IF NOT EXISTS `doctors` (
    `id` INT AUTO_INCREMENT PRIMARY KEY,
    `name` VARCHAR(200) NOT NULL,
    `email` VARCHAR(200) UNIQUE NOT NULL,
    `password` VARCHAR(255) NOT NULL,
    `specialization_id` INT,
    `fees` DECIMAL(10,2) DEFAULT 0,
    `created_at` TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (`specialization_id`) REFERENCES `specializations`(`id`) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 4. Patients
CREATE TABLE IF NOT EXISTS `patients` (
    `id` INT AUTO_INCREMENT PRIMARY KEY,
    `full_name` VARCHAR(200) NOT NULL,
    `email` VARCHAR(200) UNIQUE NOT NULL,
    `password` VARCHAR(255) NOT NULL,
    `phone` VARCHAR(20),
    `gender` VARCHAR(10),
    `age` INT,
    `created_at` TIMESTAMP DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 5. Appointments
CREATE TABLE IF NOT EXISTS `appointments` (
    `id` INT AUTO_INCREMENT PRIMARY KEY,
    `patient_id` INT NOT NULL,
    `doctor_id` INT NOT NULL,
    `appointment_date` DATE NOT NULL,
    `appointment_time` TIME NOT NULL,
    `status` ENUM('معلق','مؤكد','ملغي') DEFAULT 'معلق',
    `created_at` TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (`patient_id`) REFERENCES `patients`(`id`) ON DELETE CASCADE,
    FOREIGN KEY (`doctor_id`) REFERENCES `doctors`(`id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 6. Medical Records
CREATE TABLE IF NOT EXISTS `medical_records` (
    `id` INT AUTO_INCREMENT PRIMARY KEY,
    `appointment_id` INT NOT NULL,
    `patient_id` INT NOT NULL,
    `doctor_id` INT NOT NULL,
    `diagnosis` TEXT,
    `treatment` TEXT,
    `notes` TEXT,
    `created_at` TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (`appointment_id`) REFERENCES `appointments`(`id`) ON DELETE CASCADE,
    FOREIGN KEY (`patient_id`) REFERENCES `patients`(`id`) ON DELETE CASCADE,
    FOREIGN KEY (`doctor_id`) REFERENCES `doctors`(`id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- =============================================
-- Sample Data
-- =============================================

-- Admin
INSERT INTO `admins` (`username`, `password`) VALUES
('admin', '123456');

-- Specializations
INSERT INTO `specializations` (`name`) VALUES
('جراحة عامة'),
('قلب وأوعية دموية'),
('عظام'),
('جلدية'),
('أورام'),
('مخ وأعصاب'),
('أطفال'),
('نساء وتوليد'),
('أنف وأذن وحنجرة'),
('عيون'),
('أسنان'),
('باطنة'),
('مسالك بولية'),
('نفسية');

-- Doctors
INSERT INTO `doctors` (`name`, `email`, `password`, `specialization_id`, `fees`) VALUES
('د/ أحمد فتحي', 'ahmed@hms.com', '123456', 2, 150.00),
('د/ حمادة سعد', 'hamada@hms.com', '123456', 1, 200.00),
('د/ نبيلة لاظ', 'nabila@hms.com', '123456', 3, 180.00),
('د/ معتز الصفي', 'motaz@hms.com', '123456', 4, 120.00),
('د/ أحمد حسن', 'ahmedh@hms.com', '123456', 5, 300.00),
('د/ سلمى أنور', 'salma@hms.com', '123456', 13, 250.00),
('د/ مصطفى حسن', 'mostafa@hms.com', '123456', 1, 160.00),
('د/ أحمد عكاشة', 'okasha@hms.com', '123456', 8, 350.00),
('د/ مصطفى لملوم', 'lamlom@hms.com', '123456', 11, 200.00),
('د/ هدى يوسف', 'hoda@hms.com', '123456', 6, 280.00);

-- Patients
INSERT INTO `patients` (`full_name`, `email`, `password`, `phone`, `gender`, `age`) VALUES
('زياد ياسر', 'zeyad@hms.com', '123456', '01012345678', 'ذكر', 22),
('محمد عبدالعظيم', 'mohamed@hms.com', '123456', '01098765432', 'ذكر', 25),
('أمنة صلاح', 'amna@hms.com', '123456', '01112233445', 'أنثى', 30),
('علي حسام', 'ali@hms.com', '123456', '01234567890', 'ذكر', 28),
('شيماء عبدالله', 'shaimaa@hms.com', '123456', '01055667788', 'أنثى', 35);

-- Appointments
INSERT INTO `appointments` (`patient_id`, `doctor_id`, `appointment_date`, `appointment_time`, `status`) VALUES
(1, 1, '2026-05-02', '10:00:00', 'مؤكد'),
(1, 3, '2026-05-03', '14:30:00', 'معلق'),
(2, 2, '2026-05-02', '11:00:00', 'مؤكد'),
(3, 4, '2026-05-04', '09:00:00', 'معلق'),
(4, 5, '2026-05-02', '15:00:00', 'ملغي'),
(5, 8, '2026-05-05', '10:30:00', 'معلق'),
(2, 1, '2026-05-06', '12:00:00', 'معلق'),
(3, 9, '2026-05-03', '16:00:00', 'مؤكد');

-- Medical Records
INSERT INTO `medical_records` (`appointment_id`, `patient_id`, `doctor_id`, `diagnosis`, `treatment`, `notes`) VALUES
(1, 1, 1, 'ارتفاع ضغط الدم - درجة أولى', 'أملوديبين 5 مجم يوميًا - متابعة بعد شهر', 'المريض يعاني من صداع متكرر - تم عمل ECG طبيعي'),
(3, 2, 2, 'التهاب الزائدة الدودية الحاد', 'تم إجراء عملية استئصال الزائدة بالمنظار', 'العملية تمت بنجاح - متابعة بعد أسبوع لفك الغرز'),
(8, 3, 9, 'تسوس الضرس العلوي الأيمن', 'حشو عصب + تركيب طربوش', 'المريضة تحتاج متابعة بعد أسبوعين');
