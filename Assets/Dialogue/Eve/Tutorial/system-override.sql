-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Jun 16, 2026 at 06:39 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.1.25

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `system-override`
--

-- --------------------------------------------------------

--
-- Table structure for table `gallery`
--

CREATE TABLE `gallery` (
  `gallery_id` int(11) NOT NULL,
  `image_path` varchar(255) NOT NULL,
  `gallery_title` varchar(255) NOT NULL,
  `gallery_description` varchar(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `gallery`
--

INSERT INTO `gallery` (`gallery_id`, `image_path`, `gallery_title`, `gallery_description`) VALUES
(13, 'uploads/gallery/1780817267_861840ce44f1c76a0270.png', 'Inside the Grid', 'Step directly into the digital frontier. This preview highlights the sharp, geometric world design and high-energy style of System Override. From the stylized character models to the clean, illuminated environments, every sector is built to immerse you de'),
(14, 'uploads/gallery/1780820813_e2d695f359092712eada.png', 'Street-Level Exploration', 'This action-oriented screenshot from System Override shows the protagonist, customized with a distinctive blue-spiky hairstyle and the team’s green-patterned tactical gear, standing ready on a stylized city street. The scene introduces players to core nav');

-- --------------------------------------------------------

--
-- Table structure for table `game_patches`
--

CREATE TABLE `game_patches` (
  `patch_id` int(11) NOT NULL,
  `patch_path` varchar(255) NOT NULL,
  `patch_description` text NOT NULL,
  `patch_version` varchar(100) NOT NULL,
  `patch_type` varchar(100) NOT NULL,
  `patch_release` date NOT NULL,
  `patch_title` varchar(100) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `game_patches`
--

INSERT INTO `game_patches` (`patch_id`, `patch_path`, `patch_description`, `patch_version`, `patch_type`, `patch_release`, `patch_title`) VALUES
(6, 'uploads/patches/1780817148_ae193cb050f9b78e4b4f.png', 'The terminal is live. Welcome to the initial deployment of System Override. We have stabilized the core compilation simulator, calibrated the 3D grid environments, and patched initial logical anomalies. Step into the mainframe, sequence your code, and take control. The system is waiting.', '1.0.0', 'major', '2026-06-07', 'System_Initialize'),
(7, 'uploads/patches/1781626983_157f5367b7b07c50e980.png', 'The central mainframe belongs to us now. We’ve successfully executed the City System Override, and we’re pushing a quick hotfix to keep the corporate cleanup crews out of our new digital playground.\r\n\r\nGrid Lockdown: Locked the megacorp admins out of the primary traffic and power grids. The city runs on our clock now.\r\n\r\nVending Machine Lib: Overrode the commerce protocols. Enjoy free synth-caff at all Sector 4 terminals.', '1.0.1', 'minor', '2026-06-12', 'District 1 Axion');

-- --------------------------------------------------------

--
-- Table structure for table `migrations`
--

CREATE TABLE `migrations` (
  `id` bigint(20) UNSIGNED NOT NULL,
  `version` varchar(255) NOT NULL,
  `class` varchar(255) NOT NULL,
  `group` varchar(255) NOT NULL,
  `namespace` varchar(255) NOT NULL,
  `time` int(11) NOT NULL,
  `batch` int(11) UNSIGNED NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `user_feedback`
--

CREATE TABLE `user_feedback` (
  `feedback_id` int(11) NOT NULL,
  `username` varchar(100) NOT NULL,
  `feedback_type` varchar(100) NOT NULL,
  `comment` text NOT NULL,
  `created_at` datetime NOT NULL,
  `email` varchar(255) NOT NULL,
  `updated_at` datetime NOT NULL,
  `status` enum('unread','reviewed') NOT NULL DEFAULT 'unread'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Indexes for dumped tables
--

--
-- Indexes for table `gallery`
--
ALTER TABLE `gallery`
  ADD PRIMARY KEY (`gallery_id`);

--
-- Indexes for table `game_patches`
--
ALTER TABLE `game_patches`
  ADD PRIMARY KEY (`patch_id`);

--
-- Indexes for table `migrations`
--
ALTER TABLE `migrations`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `user_feedback`
--
ALTER TABLE `user_feedback`
  ADD PRIMARY KEY (`feedback_id`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `gallery`
--
ALTER TABLE `gallery`
  MODIFY `gallery_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=15;

--
-- AUTO_INCREMENT for table `game_patches`
--
ALTER TABLE `game_patches`
  MODIFY `patch_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=8;

--
-- AUTO_INCREMENT for table `migrations`
--
ALTER TABLE `migrations`
  MODIFY `id` bigint(20) UNSIGNED NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `user_feedback`
--
ALTER TABLE `user_feedback`
  MODIFY `feedback_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=18;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
