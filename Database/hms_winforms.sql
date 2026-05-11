-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: May 01, 2026 at 07:47 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `hms_winforms`
--

-- --------------------------------------------------------

--
-- Table structure for table `admins`
--

CREATE TABLE `admins` (
  `id` int(11) NOT NULL,
  `username` varchar(100) NOT NULL,
  `password` varchar(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `admins`
--

INSERT INTO `admins` (`id`, `username`, `password`) VALUES
(1, 'admin', '123456');

-- --------------------------------------------------------

--
-- Table structure for table `appointments`
--

CREATE TABLE `appointments` (
  `id` int(11) NOT NULL,
  `patient_id` int(11) NOT NULL,
  `doctor_id` int(11) NOT NULL,
  `appointment_date` date NOT NULL,
  `appointment_time` time NOT NULL,
  `status` enum('معلق','مؤكد','ملغي') DEFAULT 'معلق',
  `created_at` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `appointments`
--

INSERT INTO `appointments` (`id`, `patient_id`, `doctor_id`, `appointment_date`, `appointment_time`, `status`, `created_at`) VALUES
(1, 1, 1, '2026-05-02', '10:00:00', 'مؤكد', '2026-05-01 11:44:18'),
(2, 1, 3, '2026-05-03', '14:30:00', 'معلق', '2026-05-01 11:44:18'),
(3, 2, 2, '2026-05-02', '11:00:00', 'مؤكد', '2026-05-01 11:44:18'),
(4, 3, 4, '2026-05-04', '09:00:00', 'معلق', '2026-05-01 11:44:18'),
(5, 4, 5, '2026-05-02', '15:00:00', 'ملغي', '2026-05-01 11:44:18'),
(6, 5, 8, '2026-05-05', '10:30:00', 'معلق', '2026-05-01 11:44:18'),
(7, 2, 1, '2026-05-06', '12:00:00', 'مؤكد', '2026-05-01 11:44:18'),
(8, 3, 9, '2026-05-03', '16:00:00', 'مؤكد', '2026-05-01 11:44:18');

-- --------------------------------------------------------

--
-- Table structure for table `doctors`
--

CREATE TABLE `doctors` (
  `id` int(11) NOT NULL,
  `name` varchar(200) NOT NULL,
  `email` varchar(200) NOT NULL,
  `password` varchar(255) NOT NULL,
  `specialization_id` int(11) DEFAULT NULL,
  `fees` decimal(10,2) DEFAULT 0.00,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `doctors`
--

INSERT INTO `doctors` (`id`, `name`, `email`, `password`, `specialization_id`, `fees`, `created_at`) VALUES
(1, 'د/ أحمد فتحي', 'ahmed@hms.com', '123456', 2, 150.00, '2026-05-01 11:44:18'),
(2, 'د/ حمادة سعد', 'hamada@hms.com', '123456', 1, 200.00, '2026-05-01 11:44:18'),
(3, 'د/ نبيلة لاظ', 'nabila@hms.com', '123456', 3, 180.00, '2026-05-01 11:44:18'),
(4, 'د/ معتز الصفي', 'motaz@hms.com', '123456', 4, 120.00, '2026-05-01 11:44:18'),
(5, 'د/ أحمد حسن', 'ahmedh@hms.com', '123456', 5, 300.00, '2026-05-01 11:44:18'),
(6, 'د/ سلمى أنور', 'salma@hms.com', '123456', 13, 250.00, '2026-05-01 11:44:18'),
(7, 'د/ مصطفى حسن', 'mostafa@hms.com', '123456', 1, 160.00, '2026-05-01 11:44:18'),
(8, 'د/ أحمد عكاشة', 'okasha@hms.com', '123456', 8, 350.00, '2026-05-01 11:44:18'),
(9, 'د/ مصطفى لملوم', 'lamlom@hms.com', '123456', 11, 200.00, '2026-05-01 11:44:18'),
(10, 'د/ هدى يوسف', 'hoda@hms.com', '123456', 6, 280.00, '2026-05-01 11:44:18');

-- --------------------------------------------------------

--
-- Table structure for table `medical_records`
--

CREATE TABLE `medical_records` (
  `id` int(11) NOT NULL,
  `appointment_id` int(11) NOT NULL,
  `patient_id` int(11) NOT NULL,
  `doctor_id` int(11) NOT NULL,
  `diagnosis` text DEFAULT NULL,
  `treatment` text DEFAULT NULL,
  `notes` text DEFAULT NULL,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `medical_records`
--

INSERT INTO `medical_records` (`id`, `appointment_id`, `patient_id`, `doctor_id`, `diagnosis`, `treatment`, `notes`, `created_at`) VALUES
(1, 1, 1, 1, 'ارتفاع ضغط الدم - درجة أولى', 'أملوديبين 5 مجم يوميًا - متابعة بعد شهر', 'المريض يعاني من صداع متكرر - تم عمل ECG طبيعي', '2026-05-01 11:44:18'),
(2, 3, 2, 2, 'التهاب الزائدة الدودية الحاد', 'تم إجراء عملية استئصال الزائدة بالمنظار', 'العملية تمت بنجاح - متابعة بعد أسبوع لفك الغرز', '2026-05-01 11:44:18'),
(3, 8, 3, 9, 'تسوس الضرس العلوي الأيمن', 'حشو عصب + تركيب طربوش', 'المريضة تحتاج متابعة بعد أسبوعين', '2026-05-01 11:44:18');

-- --------------------------------------------------------

--
-- Table structure for table `patients`
--

CREATE TABLE `patients` (
  `id` int(11) NOT NULL,
  `full_name` varchar(200) NOT NULL,
  `email` varchar(200) NOT NULL,
  `password` varchar(255) NOT NULL,
  `phone` varchar(20) DEFAULT NULL,
  `gender` varchar(10) DEFAULT NULL,
  `age` int(11) DEFAULT NULL,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `patients`
--

INSERT INTO `patients` (`id`, `full_name`, `email`, `password`, `phone`, `gender`, `age`, `created_at`) VALUES
(1, 'زياد ياسر', 'zeyad@hms.com', '123456', '01012345678', 'ذكر', 22, '2026-05-01 11:44:18'),
(2, 'محمد عبدالعظيم', 'mohamed@hms.com', '123456', '01098765432', 'ذكر', 25, '2026-05-01 11:44:18'),
(3, 'أمنة صلاح', 'amna@hms.com', '123456', '01112233445', 'أنثى', 30, '2026-05-01 11:44:18'),
(4, 'علي حسام', 'ali@hms.com', '123456', '01234567890', 'ذكر', 28, '2026-05-01 11:44:18'),
(5, 'شيماء عبدالله', 'shaimaa@hms.com', '123456', '01055667788', 'أنثى', 35, '2026-05-01 11:44:18');

-- --------------------------------------------------------

--
-- Table structure for table `specializations`
--

CREATE TABLE `specializations` (
  `id` int(11) NOT NULL,
  `name` varchar(200) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `specializations`
--

INSERT INTO `specializations` (`id`, `name`) VALUES
(1, 'جراحة عامة'),
(2, 'قلب وأوعية دموية'),
(3, 'عظام'),
(4, 'جلدية'),
(5, 'أورام'),
(6, 'مخ وأعصاب'),
(8, 'نساء وتوليد'),
(9, 'أنف وأذن وحنجرة'),
(10, 'عيون'),
(11, 'أسنان'),
(12, 'باطنة'),
(13, 'مسالك بولية'),
(14, 'نفسية');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `admins`
--
ALTER TABLE `admins`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `appointments`
--
ALTER TABLE `appointments`
  ADD PRIMARY KEY (`id`),
  ADD KEY `patient_id` (`patient_id`),
  ADD KEY `doctor_id` (`doctor_id`);

--
-- Indexes for table `doctors`
--
ALTER TABLE `doctors`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `email` (`email`),
  ADD KEY `specialization_id` (`specialization_id`);

--
-- Indexes for table `medical_records`
--
ALTER TABLE `medical_records`
  ADD PRIMARY KEY (`id`),
  ADD KEY `appointment_id` (`appointment_id`),
  ADD KEY `patient_id` (`patient_id`),
  ADD KEY `doctor_id` (`doctor_id`);

--
-- Indexes for table `patients`
--
ALTER TABLE `patients`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `email` (`email`);

--
-- Indexes for table `specializations`
--
ALTER TABLE `specializations`
  ADD PRIMARY KEY (`id`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `admins`
--
ALTER TABLE `admins`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- AUTO_INCREMENT for table `appointments`
--
ALTER TABLE `appointments`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=9;

--
-- AUTO_INCREMENT for table `doctors`
--
ALTER TABLE `doctors`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT for table `medical_records`
--
ALTER TABLE `medical_records`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `patients`
--
ALTER TABLE `patients`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT for table `specializations`
--
ALTER TABLE `specializations`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=15;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `appointments`
--
ALTER TABLE `appointments`
  ADD CONSTRAINT `appointments_ibfk_1` FOREIGN KEY (`patient_id`) REFERENCES `patients` (`id`) ON DELETE CASCADE,
  ADD CONSTRAINT `appointments_ibfk_2` FOREIGN KEY (`doctor_id`) REFERENCES `doctors` (`id`) ON DELETE CASCADE;

--
-- Constraints for table `doctors`
--
ALTER TABLE `doctors`
  ADD CONSTRAINT `doctors_ibfk_1` FOREIGN KEY (`specialization_id`) REFERENCES `specializations` (`id`) ON DELETE SET NULL;

--
-- Constraints for table `medical_records`
--
ALTER TABLE `medical_records`
  ADD CONSTRAINT `medical_records_ibfk_1` FOREIGN KEY (`appointment_id`) REFERENCES `appointments` (`id`) ON DELETE CASCADE,
  ADD CONSTRAINT `medical_records_ibfk_2` FOREIGN KEY (`patient_id`) REFERENCES `patients` (`id`) ON DELETE CASCADE,
  ADD CONSTRAINT `medical_records_ibfk_3` FOREIGN KEY (`doctor_id`) REFERENCES `doctors` (`id`) ON DELETE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
