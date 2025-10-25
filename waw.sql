-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: localhost
-- Generation Time: Oct 25, 2025 at 08:29 AM
-- Server version: 10.4.28-MariaDB
-- PHP Version: 8.2.4

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `waw`
--

-- --------------------------------------------------------

--
-- Table structure for table `addresses`
--

CREATE TABLE `addresses` (
  `Id` int(11) NOT NULL,
  `Name` longtext NOT NULL,
  `UserId` longtext NOT NULL,
  `Latitude` double NOT NULL,
  `Longitude` double NOT NULL,
  `DefaultAddress` tinyint(1) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `addresses`
--

INSERT INTO `addresses` (`Id`, `Name`, `UserId`, `Latitude`, `Longitude`, `DefaultAddress`, `CreatedAt`) VALUES
(12, 'Office', '9a30b367-85f6-45e0-9208-fd63149109d3', 26.960415301936052, 49.638751074671745, 1, '2025-03-10 19:37:36.770526'),
(13, 'Home', '9a30b367-85f6-45e0-9208-fd63149109d3', 26.96560717385704, 49.646809247824855, 0, '2025-03-11 21:57:28.207961'),
(14, 'home', 'c020217a-d989-4fb6-a88e-b3249d6a53d3', 24.74613249995702, 46.63871068507433, 1, '2025-04-20 11:07:03.275084');

-- --------------------------------------------------------

--
-- Table structure for table `aspnetroleclaims`
--

CREATE TABLE `aspnetroleclaims` (
  `Id` int(11) NOT NULL,
  `RoleId` varchar(255) NOT NULL,
  `ClaimType` longtext DEFAULT NULL,
  `ClaimValue` longtext DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `aspnetroles`
--

CREATE TABLE `aspnetroles` (
  `Id` varchar(255) NOT NULL,
  `Name` varchar(256) DEFAULT NULL,
  `NormalizedName` varchar(256) DEFAULT NULL,
  `ConcurrencyStamp` longtext DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `aspnetroles`
--

INSERT INTO `aspnetroles` (`Id`, `Name`, `NormalizedName`, `ConcurrencyStamp`) VALUES
('425c3514-2aec-43fb-b459-7e94d8a379de', 'customer', 'CUSTOMER', '452fe7d6-4e48-4036-bc6a-aeea55d70c21'),
('54c2c564-785e-42df-a244-d34c19531ce1', 'driver', 'DRIVER', 'b11a1903-ad39-4609-b92a-b6d8a14e338e'),
('d495d1e8-e05d-4141-ae35-beaa93bd18f6', 'store', 'STORE', 'e71d5dd2-3e79-412b-b58c-a52391ca5e4f');

-- --------------------------------------------------------

--
-- Table structure for table `aspnetuserclaims`
--

CREATE TABLE `aspnetuserclaims` (
  `Id` int(11) NOT NULL,
  `UserId` varchar(255) NOT NULL,
  `ClaimType` longtext DEFAULT NULL,
  `ClaimValue` longtext DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `aspnetuserlogins`
--

CREATE TABLE `aspnetuserlogins` (
  `LoginProvider` varchar(255) NOT NULL,
  `ProviderKey` varchar(255) NOT NULL,
  `ProviderDisplayName` longtext DEFAULT NULL,
  `UserId` varchar(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `aspnetuserroles`
--

CREATE TABLE `aspnetuserroles` (
  `UserId` varchar(255) NOT NULL,
  `RoleId` varchar(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `aspnetuserroles`
--

INSERT INTO `aspnetuserroles` (`UserId`, `RoleId`) VALUES
('25491512-c50a-49e6-9708-7a99a8edb691', '54c2c564-785e-42df-a244-d34c19531ce1'),
('284c9e30-fc46-4945-bf88-445ced710bbd', '425c3514-2aec-43fb-b459-7e94d8a379de'),
('2f69999b-9ca1-4fff-ac40-424d89540e41', 'd495d1e8-e05d-4141-ae35-beaa93bd18f6'),
('47f97494-df39-4489-a7a7-339e300b665c', 'd495d1e8-e05d-4141-ae35-beaa93bd18f6'),
('480102e3-fa30-4cc4-9418-8c53765e4c79', '54c2c564-785e-42df-a244-d34c19531ce1'),
('4fc4536f-01a9-42ab-8b54-00db76d3fc47', 'd495d1e8-e05d-4141-ae35-beaa93bd18f6'),
('5b0018e8-baab-40ca-ab11-45e9f6834bc9', '54c2c564-785e-42df-a244-d34c19531ce1'),
('738e827c-e1d7-409c-8aed-f5b57e7efb52', 'd495d1e8-e05d-4141-ae35-beaa93bd18f6'),
('816a2390-cc68-4c7a-8851-db6c7c6446e3', '54c2c564-785e-42df-a244-d34c19531ce1'),
('9a30b367-85f6-45e0-9208-fd63149109d3', '425c3514-2aec-43fb-b459-7e94d8a379de'),
('9b9e5248-9c94-4115-bba7-edda706c2a09', 'd495d1e8-e05d-4141-ae35-beaa93bd18f6'),
('a0a876ef-40b7-4d0f-bfc1-1857d39bc9e5', 'd495d1e8-e05d-4141-ae35-beaa93bd18f6'),
('cf3e4684-b962-4194-9712-b2bf32d21819', '425c3514-2aec-43fb-b459-7e94d8a379de'),
('e3fb90a6-cc76-403a-90b8-17a96f8ee863', 'd495d1e8-e05d-4141-ae35-beaa93bd18f6'),
('e8d20433-d44e-4063-ac78-e731e2a89b4c', '425c3514-2aec-43fb-b459-7e94d8a379de'),
('ee6595d4-1fdb-41aa-b70c-4848f3c6805b', '425c3514-2aec-43fb-b459-7e94d8a379de'),
('f3a80d0f-ce93-4e20-8b45-f582d4db4fc3', '425c3514-2aec-43fb-b459-7e94d8a379de');

-- --------------------------------------------------------

--
-- Table structure for table `aspnetusers`
--

CREATE TABLE `aspnetusers` (
  `Id` varchar(255) NOT NULL,
  `Role` longtext NOT NULL,
  `FullName` longtext NOT NULL,
  `DeviceToken` longtext DEFAULT NULL,
  `Status` longtext NOT NULL,
  `Code` longtext DEFAULT NULL,
  `City` longtext DEFAULT NULL,
  `SellerLogo` longtext DEFAULT NULL,
  `DriverVehicle` longtext DEFAULT NULL,
  `Latitude` double DEFAULT NULL,
  `Longitude` double DEFAULT NULL,
  `ProfileImage` longtext DEFAULT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `UserName` varchar(256) DEFAULT NULL,
  `NormalizedUserName` varchar(256) DEFAULT NULL,
  `Email` varchar(256) DEFAULT NULL,
  `NormalizedEmail` varchar(256) DEFAULT NULL,
  `EmailConfirmed` tinyint(1) NOT NULL,
  `PasswordHash` longtext DEFAULT NULL,
  `SecurityStamp` longtext DEFAULT NULL,
  `ConcurrencyStamp` longtext DEFAULT NULL,
  `PhoneNumber` longtext DEFAULT NULL,
  `PhoneNumberConfirmed` tinyint(1) NOT NULL,
  `TwoFactorEnabled` tinyint(1) NOT NULL,
  `LockoutEnd` datetime(6) DEFAULT NULL,
  `LockoutEnabled` tinyint(1) NOT NULL,
  `AccessFailedCount` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `aspnetusers`
--

INSERT INTO `aspnetusers` (`Id`, `Role`, `FullName`, `DeviceToken`, `Status`, `Code`, `City`, `SellerLogo`, `DriverVehicle`, `Latitude`, `Longitude`, `ProfileImage`, `CreatedAt`, `UserName`, `NormalizedUserName`, `Email`, `NormalizedEmail`, `EmailConfirmed`, `PasswordHash`, `SecurityStamp`, `ConcurrencyStamp`, `PhoneNumber`, `PhoneNumberConfirmed`, `TwoFactorEnabled`, `LockoutEnd`, `LockoutEnabled`, `AccessFailedCount`) VALUES
('25491512-c50a-49e6-9708-7a99a8edb691', 'driver', 'Ahmed', 'sampe-token', 'Pending', '0623', 'Jubail', NULL, 'Toyota,Camry,2020,Abc123', 22.5, 49.6, NULL, '2025-03-10 19:01:02.756023', '+966544444444', '+966544444444', 'driver@waw.net', 'DRIVER@WAW.NET', 0, 'AQAAAAEAACcQAAAAEMwbGE+kbiSMt0jr2NJfyJTX869fDqhwuFfn/Tw+FKFS7EYjENY8W6uywfOMh96Ajg==', 'T67AUBDJ2BEUFNHTGVQHUT6BDW2ANDYO', '871c1147-bb31-4c57-9664-dc93674ea464', NULL, 0, 0, NULL, 1, 0),
('284c9e30-fc46-4945-bf88-445ced710bbd', 'customer', 'Ahmed Khallaf', 'fcm-token-123', 'Pending', '0070', 'Jubail', NULL, NULL, 40.7128, -74.006, '/uploads/customers/532a3c70-ffdc-4997-b2e3-924b4846576b.png', '2025-03-10 14:43:53.551685', '+966578171495', '+966578171495', 'ahe@example.com', 'AHE@EXAMPLE.COM', 0, 'AQAAAAEAACcQAAAAEGgCbJeT/bFfCV/np4BBBYJxszJ+zzDtaWIvqfoOHcvZIP0CxZfTWeYVSou2p3GPnw==', 'DKMWBZGK3TCBO2JHICTHA3UFTOK5SQGL', '1a0f75f8-70a7-4a81-946b-3b2c64a5b13e', '96654346765', 0, 0, NULL, 1, 0),
('2f69999b-9ca1-4fff-ac40-424d89540e41', 'store', 'dffhgfhgf', NULL, 'Pending', '0502', 'hi ail', NULL, NULL, 26.965606900176063, 49.646809101104736, NULL, '2025-04-06 23:06:00.132668', '+966566666666', '+966566666666', 'ert@gdfgf.com', 'ERT@GDFGF.COM', 0, 'AQAAAAEAACcQAAAAEK/zxcFJ6ng9YOJYMays63SVfzx42hgIwH3GE3DCq80mSQCZ1W+8wvaUYC13wjGY7Q==', 'H3SBNBTSDN6SG4GYHEAP5TTICFPGH45R', 'c93a5bf8-0dae-42e1-915b-ed574feca128', NULL, 0, 0, NULL, 1, 0),
('47f97494-df39-4489-a7a7-339e300b665c', 'store', 'fdggfdgf', 'ddfdsfdfg', 'Pending', '0268', 'JUBAIL', '/uploads/seller_logos/65c897e8-ac12-43d7-8f3d-35ce7c2eaffb_ChatGPT Image 12 يونيو 2025، 12_50_37 ص.png', 'hghjghf', 11, 22, '/uploads/profile_images/dad20460-8787-4397-b682-4f595279f07f_ChatGPT Image 12 يونيو 2025، 12_50_37 ص.png', '2025-06-12 06:13:48.463854', 'fdgdfgdfddddd', 'FDGDFGDFDDDDD', 'dfgfdg@aaa', 'DFGFDG@AAA', 0, 'AQAAAAEAACcQAAAAEG6RXoGHKYmKemBJurgIiZK+Laa5hXp5U9h+NuEZNqGSxVBfQn7epX8U98aEkpU4eA==', 'S7WJSDUDP2YJGFR4ZLX3SBQLLCLCNXGR', '59ac32bd-a3f1-4019-abe1-308f16326902', NULL, 0, 0, NULL, 1, 0),
('480102e3-fa30-4cc4-9418-8c53765e4c79', 'driver', 'Ahmed mm', NULL, 'Pending', '0681', 'Juba is', NULL, 'ABC,did,2012,44345', 37.78583393502708, -122.40641713142396, '/uploads/7df5d00e-796e-41c6-9375-6911045786ce_WhatsApp Image 2025-06-11 at 11.56.21 AM.jpeg', '2025-06-10 08:00:50.855184', '+966599999999', '+966599999999', 'kk@bbb.com', 'KK@BBB.COM', 0, 'AQAAAAEAACcQAAAAEInvriO20conXxf9rO9zvEut2f3uctUrISC2bx7/esYKkizEHNsyTttzT8w/shUm7g==', 'OHCIYT3BTRIO6N62W4J7MTSK5SYOX5AW', 'f9c0c2b4-87b6-4f17-a5e3-599485cc39f7', NULL, 0, 0, NULL, 1, 0),
('4fc4536f-01a9-42ab-8b54-00db76d3fc47', 'store', 'متجر مجد', NULL, 'Pending', '0313', 'Jubail', NULL, NULL, 21.5, 22.4, NULL, '2025-03-10 18:43:20.467738', '+966533333333', '+966533333333', 'majd@wawsa.net', 'MAJD@WAWSA.NET', 0, 'AQAAAAEAACcQAAAAEIcIkaOlg1QoQ9P7g0LqGkEfsdCls3R+N3gHUUp3faIaRItW7ghO4ay0clmf9PZ4qg==', '7GVIWTAWEIA2X3QJMAQCUETXJSGC7GPA', '17d076b2-3cec-402e-8f58-3ecb9fd58d42', NULL, 0, 0, NULL, 1, 0),
('5b0018e8-baab-40ca-ab11-45e9f6834bc9', 'driver', 'Ali Qamer', NULL, 'Pending', '0710', 'Juba I’m', NULL, 'ABC,ff,2011,4758', 37.78583393502708, -122.40641713142396, NULL, '2025-06-10 07:16:54.101707', '+966577777777', '+966577777777', 'hh@gg.com', 'HH@GG.COM', 0, 'AQAAAAEAACcQAAAAEPbEUFpEb3m2UCPEAZIHXgUrVl8Xm0Z8paARsahnpCejwkW5S7SCPMpCsRsVKelvVw==', 'XXERUB5IWJWDNFOZMOFF52PGUWDKLMCN', 'dfde6ca8-1dd6-4cf3-a079-14216b8fd51d', NULL, 0, 0, NULL, 1, 0),
('738e827c-e1d7-409c-8aed-f5b57e7efb52', 'store', 'aa', 'ddfdsfdfg', 'Pending', '0895', 'Jubail', NULL, 'hghjghf', 22, 22, NULL, '2025-06-12 06:12:20.132562', 'sddfdsdf', 'SDDFDSDF', 'fdsfdfd@jfkh.com', 'FDSFDFD@JFKH.COM', 0, 'AQAAAAEAACcQAAAAEGDlOyBsy6LyIKmtO1xS2Dgd9ULJy2njt0itkk/G5V4N7GyTOZe0ddWmCkAFoATaWA==', 'U57QN2UASMFX67D2EDSLGJM2LY5VZNWU', '23930190-2b28-4596-bc66-f8a621ad2403', NULL, 0, 0, NULL, 1, 0),
('816a2390-cc68-4c7a-8851-db6c7c6446e3', 'driver', 'gdgdgdf', NULL, 'Pending', '0629', 'hi ail', NULL, 'Toyota , Camry,2010,A2345', 26.965606900176063, 49.646809101104736, NULL, '2025-04-06 23:03:17.989010', '+966555555555', '+966555555555', 'gdfgf@dfdsf.com', 'GDFGF@DFDSF.COM', 0, 'AQAAAAEAACcQAAAAENiFknJXcvG25N1rTYc/cGpTfXO6Em4yBoZ+5Sgu8RAU6yMUNF1rSPoEOgzlQaNuIw==', 'DHSFZNVYOOF3A32MX55OCIVVHBYYUGPK', 'ccba7b26-6b9f-4ab1-b4f5-3c9563b8cf0d', NULL, 0, 0, NULL, 1, 0),
('9a30b367-85f6-45e0-9208-fd63149109d3', 'customer', 'Ahmed Ali', NULL, 'Pending', '0827', 'fgdfhfghgh', NULL, NULL, NULL, NULL, '/uploads/customers/009e39d3-51e3-46e7-b7e6-977091e10cdb.jpeg', '2025-03-27 18:12:35.435354', '+966500000000', '+966500000000', 'aebrahima830@gmail.com', 'AEBRAHIMA830@GMAIL.COM', 0, 'AQAAAAEAACcQAAAAEG32yAIDL+NqtQwiFClSVtF9P4LS9b2aCd/41HlVzyDo9BHFWOBICX6WeR61QC/GsQ==', 'XNGE4L7Q7AB4RQSRA2LSOTA23YZKWLTP', '026791f3-fbe6-44d0-82a5-61fab6e15a5f', '544565465', 0, 0, NULL, 1, 0),
('9b9e5248-9c94-4115-bba7-edda706c2a09', 'store', 'fdfgfgfggf', 'dsfdfgdfgf', 'Pending', '0463', 'JUBAIL', '/uploads/seller_logos/d73b884e-1b40-45bf-bd12-3ad370708061_WhatsApp Image 2025-06-11 at 11.56.21 AM.jpeg', 'dffdgdfgfdg', 11, 22, '/uploads/profile_images/e94c2991-c36e-46ff-b9b1-e3754d22954e_ChatGPT Image 12 يونيو 2025، 12_50_37 ص.png', '2025-06-12 06:17:53.300980', 'gfdgghgfhg', 'GFDGGHGFHG', 'fgfggf@sadsdfdsf', 'FGFGGF@SADSDFDSF', 0, 'AQAAAAEAACcQAAAAEMoW/OzrpaiKio6sTtil0ERjWNO66NxvlL+KpKOYIZgmho5BXl9s2crj87AEG0hhww==', '2RWVSM36DDOKFSJYGIUT3HBDBITBCIA6', 'e827324d-b23a-4862-bc40-ef9efdb44037', NULL, 0, 0, NULL, 1, 0),
('a0a876ef-40b7-4d0f-bfc1-1857d39bc9e5', 'store', 'Ahmed Ali', NULL, 'Pending', '0454', 'jubail', NULL, NULL, 37.78583393502708, -122.40641713142396, NULL, '2025-05-30 12:25:56.946587', '+966511111111', '+966511111111', 'a@g.com', 'A@G.COM', 0, 'AQAAAAEAACcQAAAAEOGYqldahiwIO3afO9LWSAocoZ3abacChyUmVeOayUOk8wVPE2R/0HaK6eAfOVZJyQ==', 'KOFCTMMD2KH6KOOOKGNJVKYGIQJNUKEA', 'a10d38c8-5388-405b-a59e-1a603647c869', NULL, 0, 0, NULL, 1, 0),
('cf3e4684-b962-4194-9712-b2bf32d21819', 'customer', 'Ahmed Khallaf', 'sampe-token', 'Pending', '0424', 'Jubail', NULL, NULL, 40.7128, -74.006, NULL, '2025-03-06 21:35:28.042309', '+966578071495', '+966578071495', 'ah@example.com', 'AH@EXAMPLE.COM', 0, 'AQAAAAEAACcQAAAAEGvXzR/d+XDk68XxCpEanU4+xpXU2Hi+FDaXYUOiTyYyXDuYzNhediUxvAqWoWU2iw==', '5BHB6HZKDYALCE4UHWREL6AOBYS7JZ5X', '140b9cc0-68e2-48f5-a8e7-706268c5ebee', NULL, 0, 0, NULL, 1, 0),
('e3fb90a6-cc76-403a-90b8-17a96f8ee863', 'store', 'Apple Store', NULL, 'Pending', '0216', 'jubail', NULL, NULL, 37.78583393502708, -122.40641713142396, NULL, '2025-06-10 08:08:29.329853', '+966588888888', '+966588888888', 'appple@gg.com', 'APPPLE@GG.COM', 0, 'AQAAAAEAACcQAAAAEJG0CdEUfzovdQbDNro5IbwXfsSed6KeGZ76L2APWscmgFrLPBXO3KDCV8Siu/PHMQ==', '4JPNCFMNIP53NCPDE2W34XNYN6PJWOZ3', 'fcbdec75-5b1a-49f7-94ff-bda74762d110', NULL, 0, 0, NULL, 1, 0),
('e8d20433-d44e-4063-ac78-e731e2a89b4c', 'customer', 'حسين', NULL, 'Pending', '0836', 'fgfhh', NULL, NULL, NULL, NULL, '/uploads/customers/c4552deb-2662-44e0-8e10-3c6dc17f64eb.jpeg', '2025-03-28 13:53:10.753878', '+966504791574', '+966504791574', 'hg1397@hotmail.com', 'HG1397@HOTMAIL.COM', 0, 'AQAAAAEAACcQAAAAEDY5CAcGfVqmY5XDtHh3wxwJ07VwCosSULwrEFR7YFTyuJX/Om1b2jauycn6O6tAGQ==', 'XVDUAFOFTY3LKZLDGBOXZKLUMYO2AVTX', 'a803b352-f684-4c4a-b06e-68e59c20335d', '54354646', 0, 0, NULL, 1, 0),
('ee6595d4-1fdb-41aa-b70c-4848f3c6805b', 'customer', 'Ahmed Ali', 'sampe-token', 'Pending', '0064', NULL, NULL, NULL, NULL, NULL, NULL, '2025-03-10 18:32:11.932096', '+966522222222', '+966522222222', 'aebra@mail.com', 'AEBRA@MAIL.COM', 0, 'AQAAAAEAACcQAAAAEFoCzfbBDmWRUhFHWPFM29+jpJdx5VODaCWKIQ+5MpywvaR2dpghnNvRqyEaMRiYZQ==', 'ZS5QMVFLEH7LFQ3RXGKGH3IDGCTDG2SV', 'a7dbaee6-0bc8-4964-acf7-5bcc1483c97f', NULL, 0, 0, NULL, 1, 0),
('f3a80d0f-ce93-4e20-8b45-f582d4db4fc3', 'customer', 'Ahmed', NULL, 'Pending', '0213', NULL, NULL, NULL, NULL, NULL, NULL, '2025-03-10 14:48:01.681750', '+96651111111', '+96651111111', 'dhjdf@jkjdf.com', 'DHJDF@JKJDF.COM', 0, 'AQAAAAEAACcQAAAAEJlCAWZkvycQ0ehfqLRMQ1TkaDci7UMZ76842b99QPB9xKDK2zL40O4G+NHK01jAIQ==', 'ARMXFONDSDMEYLCJ7OYA334LZAZHXYSY', 'cba9c37d-f270-4729-b90b-20ecddb7eb7d', NULL, 0, 0, NULL, 1, 0);

-- --------------------------------------------------------

--
-- Table structure for table `aspnetusertokens`
--

CREATE TABLE `aspnetusertokens` (
  `UserId` varchar(255) NOT NULL,
  `LoginProvider` varchar(255) NOT NULL,
  `Name` varchar(255) NOT NULL,
  `Value` longtext DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `banners`
--

CREATE TABLE `banners` (
  `Id` int(11) NOT NULL,
  `Image` longtext NOT NULL,
  `Link` longtext NOT NULL,
  `CreatedAt` datetime(6) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `banners`
--

INSERT INTO `banners` (`Id`, `Image`, `Link`, `CreatedAt`) VALUES
(1, 'https://images.unsplash.com/photo-1607082350899-7e105aa886ae?w=1200&auto=format&fit=crop', 'https://waw.com/summer-sale', '2025-03-06 20:05:54.000000'),
(2, 'https://images.unsplash.com/photo-1607083206869-4c7672e72a8a?w=1200&auto=format&fit=crop', 'https://waw.com/new-arrivals', '2025-03-06 20:05:54.000000'),
(3, 'https://images.unsplash.com/photo-1540959733332-eab4deabeeaf?w=1200&auto=format&fit=crop', 'https://waw.com/electronics', '2025-03-06 20:05:54.000000'),
(4, 'https://images.unsplash.com/photo-1607082349566-187342175e2f?w=1200&auto=format&fit=crop', 'https://waw.com/fashion', '2025-03-06 20:05:54.000000'),
(5, 'https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=1200&auto=format&fit=crop', 'https://waw.com/special-offers', '2025-03-06 20:05:54.000000');

-- --------------------------------------------------------

--
-- Table structure for table `brands`
--

CREATE TABLE `brands` (
  `Id` int(11) NOT NULL,
  `Name` longtext NOT NULL,
  `Lgo` longtext NOT NULL,
  `CreatedAt` datetime(6) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `brands`
--

INSERT INTO `brands` (`Id`, `Name`, `Lgo`, `CreatedAt`) VALUES
(11, 'Apple inc', 'https://images.unsplash.com/photo-1494698853255-d0fa521abc6c?w=800&auto=format&fit=crop', '2025-03-06 20:05:54.000000'),
(12, 'Samsung', 'https://images.unsplash.com/photo-1610945415295-d9bbf067e59c?w=800&auto=format&fit=crop', '2025-03-06 20:05:54.000000'),
(13, 'Nike', 'https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=800&auto=format&fit=crop', '2025-03-06 20:05:54.000000'),
(14, 'Adidas', 'https://images.unsplash.com/photo-1518002171953-a080ee817e1f?w=800&auto=format&fit=crop', '2025-03-06 20:05:54.000000'),
(15, 'Sony', 'https://images.unsplash.com/photo-1607853202273-797f1c22a38e?w=800&auto=format&fit=crop', '2025-03-06 20:05:54.000000'),
(18, 'Dell', 'https://images.unsplash.com/photo-1593642532744-d377ab507dc8?w=800&auto=format&fit=crop', '2025-03-06 20:05:54.000000'),
(19, 'Asus', 'https://images.unsplash.com/photo-1625842268584-8f3296236761?w=800&auto=format&fit=crop', '2025-03-06 20:05:54.000000'),
(24, 'Samsung', 'https://images.unsplash.com/photo-1610945415295-d9bbf067e59c?w=800&auto=format&fit=crop', '2025-03-06 20:05:54.000000'),
(25, 'Nike', 'https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=800&auto=format&fit=crop', '2025-03-06 20:05:54.000000'),
(26, 'Adidas', 'https://images.unsplash.com/photo-1518002171953-a080ee817e1f?w=800&auto=format&fit=crop', '2025-03-06 20:05:54.000000'),
(27, 'Sony', 'https://images.unsplash.com/photo-1607853202273-797f1c22a38e?w=800&auto=format&fit=crop', '2025-03-06 20:05:54.000000'),
(28, 'Dell', 'https://images.unsplash.com/photo-1593642532744-d377ab507dc8?w=800&auto=format&fit=crop', '2025-03-06 20:05:54.000000'),
(29, 'Asus', 'https://images.unsplash.com/photo-1625842268584-8f3296236761?w=800&auto=format&fit=crop', '2025-03-06 20:05:54.000000');

-- --------------------------------------------------------

--
-- Table structure for table `cartitems`
--

CREATE TABLE `cartitems` (
  `Id` int(11) NOT NULL,
  `ProductId` int(11) NOT NULL,
  `UserId` varchar(255) NOT NULL,
  `Status` varchar(11) DEFAULT 'pending',
  `Price` double DEFAULT NULL,
  `OrderId` int(11) NOT NULL DEFAULT 0,
  `DriverId` varchar(255) DEFAULT NULL,
  `StoreId` varchar(255) DEFAULT NULL,
  `Quantity` int(11) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `cartitems`
--

INSERT INTO `cartitems` (`Id`, `ProductId`, `UserId`, `Status`, `Price`, `OrderId`, `DriverId`, `StoreId`, `Quantity`, `CreatedAt`) VALUES
(36, 1, 'e1a15f05-a6bc-45a8-91dc-7fa77db8fb6e', 'pending', 949.99, 21, NULL, '4fc4536f-01a9-42ab-8b54-00db76d3fc47', 3, '2025-03-20 01:12:18.647525'),
(37, 7, 'e1a15f05-a6bc-45a8-91dc-7fa77db8fb6e', 'pending', 2299.99, 22, NULL, '4fc4536f-01a9-42ab-8b54-00db76d3fc47', 2, '2025-03-20 01:12:29.722914'),
(38, 8, 'e1a15f05-a6bc-45a8-91dc-7fa77db8fb6e', 'pending', 44.99, 23, NULL, '4fc4536f-01a9-42ab-8b54-00db76d3fc47', 2, '2025-03-21 00:42:00.196296'),
(39, 7, 'e1a15f05-a6bc-45a8-91dc-7fa77db8fb6e', 'pending', 2299.99, 24, NULL, '4fc4536f-01a9-42ab-8b54-00db76d3fc47', 3, '2025-03-21 00:42:05.611703'),
(42, 8, 'e1a15f05-a6bc-45a8-91dc-7fa77db8fb6e', 'pending', 44.99, 25, NULL, '4fc4536f-01a9-42ab-8b54-00db76d3fc47', 3, '2025-03-21 21:47:44.253760'),
(43, 9, 'e1a15f05-a6bc-45a8-91dc-7fa77db8fb6e', 'pending', 279.99, 26, NULL, '4fc4536f-01a9-42ab-8b54-00db76d3fc47', 2, '2025-03-21 21:47:59.012671'),
(44, 4, 'e1a15f05-a6bc-45a8-91dc-7fa77db8fb6e', 'pending', 109.99, 27, NULL, '4fc4536f-01a9-42ab-8b54-00db76d3fc47', 1, '2025-03-24 05:36:29.750039'),
(45, 8, 'e1a15f05-a6bc-45a8-91dc-7fa77db8fb6e', 'pending', 44.99, 28, NULL, '4fc4536f-01a9-42ab-8b54-00db76d3fc47', 1, '2025-03-24 05:40:44.428762'),
(46, 6, 'e1a15f05-a6bc-45a8-91dc-7fa77db8fb6e', 'pending', 1899.99, 29, NULL, '4fc4536f-01a9-42ab-8b54-00db76d3fc47', 1, '2025-03-24 03:19:31.110498'),
(47, 4, 'e1a15f05-a6bc-45a8-91dc-7fa77db8fb6e', 'pending', 109.99, 30, NULL, '4fc4536f-01a9-42ab-8b54-00db76d3fc47', 1, '2025-03-26 21:13:13.668786'),
(48, 8, '9a30b367-85f6-45e0-9208-fd63149109d3', 'pending', 44.99, 31, NULL, '4fc4536f-01a9-42ab-8b54-00db76d3fc47', 1, '2025-04-06 20:49:44.190503'),
(49, 8, '9a30b367-85f6-45e0-9208-fd63149109d3', 'pending', 44.99, 32, NULL, '4fc4536f-01a9-42ab-8b54-00db76d3fc47', 1, '2025-04-06 21:14:15.710044'),
(50, 8, '9a30b367-85f6-45e0-9208-fd63149109d3', 'pending', 44.99, 33, NULL, '4fc4536f-01a9-42ab-8b54-00db76d3fc47', 5, '2025-04-06 23:17:32.211901'),
(53, 8, '9a30b367-85f6-45e0-9208-fd63149109d3', 'pending', 44.99, 34, NULL, '4fc4536f-01a9-42ab-8b54-00db76d3fc47', 1, '2025-04-07 02:14:30.361331'),
(54, 11, '9a30b367-85f6-45e0-9208-fd63149109d3', 'pending', 100, 35, NULL, '4fc4536f-01a9-42ab-8b54-00db76d3fc47', 1, '2025-04-07 02:19:38.244493'),
(55, 8, '9a30b367-85f6-45e0-9208-fd63149109d3', 'pending', 44.99, 36, NULL, '4fc4536f-01a9-42ab-8b54-00db76d3fc47', 6, '2025-04-08 00:14:12.372322');

-- --------------------------------------------------------

--
-- Table structure for table `categories`
--

CREATE TABLE `categories` (
  `Id` int(11) NOT NULL,
  `Name` longtext NOT NULL,
  `ParentCategoryId` int(11) DEFAULT NULL,
  `Image` longtext NOT NULL,
  `CreatedAt` datetime(6) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `categories`
--

INSERT INTO `categories` (`Id`, `Name`, `ParentCategoryId`, `Image`, `CreatedAt`) VALUES
(1, 'Electronics', 1, 'https://images.unsplash.com/photo-1498049794561-7780e7231661?w=800&auto=format&fit=crop', '2025-03-06 20:05:54.000000'),
(2, 'Fashion', 1, 'https://images.unsplash.com/photo-1445205170230-053b83016050?w=800&auto=format&fit=crop', '2025-03-06 20:05:54.000000'),
(3, 'Home & Living', 1, 'https://images.unsplash.com/photo-1513694203232-719a280e022f?w=800&auto=format&fit=crop', '2025-03-06 20:05:54.000000'),
(4, 'Sports', 1, 'https://images.unsplash.com/photo-1461896836934-ffe607ba8211?w=800&auto=format&fit=crop', '2025-03-06 20:05:54.000000'),
(5, 'Phones', 1, 'https://images.unsplash.com/photo-1511707171634-5f897ff02aa9?w=800&auto=format&fit=crop', '2025-03-06 20:05:54.000000'),
(6, 'Laptops', 1, 'https://images.unsplash.com/photo-1496181133206-80ce9b88a853?w=800&auto=format&fit=crop', '2025-03-06 20:05:54.000000'),
(7, 'Men\'s Wear', 2, 'https://images.unsplash.com/photo-1490578474895-699cd4e2cf59?w=800&auto=format&fit=crop', '2025-03-06 20:05:54.000000'),
(8, 'Women\'s Wear', 2, 'https://images.unsplash.com/photo-1483985988355-763728e1935b?w=800&auto=format&fit=crop', '2025-03-06 20:05:54.000000'),
(9, 'Kitchen', 3, 'https://images.unsplash.com/photo-1556911220-bff31c812dba?w=800&auto=format&fit=crop', '2025-03-06 20:05:54.000000'),
(10, 'Fitness', 4, 'https://images.unsplash.com/photo-1517836357463-d25dfeac3438?w=800&auto=format&fit=crop', '2025-03-06 20:05:54.000000');

-- --------------------------------------------------------

--
-- Table structure for table `orders`
--

CREATE TABLE `orders` (
  `Id` int(11) NOT NULL,
  `UserId` longtext NOT NULL,
  `DriverId` varchar(255) NOT NULL DEFAULT '-',
  `StoreId` varchar(255) NOT NULL DEFAULT '-',
  `OrderNumber` varchar(255) NOT NULL,
  `PaymentMethod` varchar(255) NOT NULL,
  `Note` varchar(255) DEFAULT NULL,
  `AddressId` int(11) NOT NULL,
  `Status` longtext NOT NULL,
  `TotalAmount` double NOT NULL,
  `DeliveryCost` double DEFAULT 20,
  `Tax` double DEFAULT 0,
  `CreatedAt` datetime(6) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `orders`
--

INSERT INTO `orders` (`Id`, `UserId`, `DriverId`, `StoreId`, `OrderNumber`, `PaymentMethod`, `Note`, `AddressId`, `Status`, `TotalAmount`, `DeliveryCost`, `Tax`, `CreatedAt`) VALUES
(36, '9a30b367-85f6-45e0-9208-fd63149109d3', '-', '4fc4536f-01a9-42ab-8b54-00db76d3fc47', 'ORD-14461214-0001', 'cash', '-', 12, 'pending', 269.94, 10, 26.994, '2025-06-10 07:54:36.131107');

-- --------------------------------------------------------

--
-- Table structure for table `products`
--

CREATE TABLE `products` (
  `Id` int(11) NOT NULL,
  `SellerId` varchar(255) NOT NULL DEFAULT '4fc4536f-01a9-42ab-8b54-00db76d3fc47',
  `CategoryId` int(11) NOT NULL,
  `BrandId` int(11) DEFAULT NULL,
  `Name` longtext NOT NULL,
  `Images` longtext NOT NULL,
  `Description` longtext NOT NULL,
  `Price` double NOT NULL,
  `StockQuantity` int(11) NOT NULL,
  `DiscountedPrice` double NOT NULL,
  `Rating` double NOT NULL,
  `IsEnabled` tinyint(1) DEFAULT 0,
  `OrderCount` double NOT NULL,
  `Views` double NOT NULL,
  `CreatedAt` datetime(6) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `products`
--

INSERT INTO `products` (`Id`, `SellerId`, `CategoryId`, `BrandId`, `Name`, `Images`, `Description`, `Price`, `StockQuantity`, `DiscountedPrice`, `Rating`, `IsEnabled`, `OrderCount`, `Views`, `CreatedAt`) VALUES
(1, '4fc4536f-01a9-42ab-8b54-00db76d3fc47', 1, 11, 'iPhone 14 Pro', 'https://images.unsplash.com/photo-1460353581641-37baddab0fa2?w=800&auto=format&fit=crop', 'Latest iPhone with amazing camera and performance', 999.99, 43, 949.99, 4.8, 0, 120, 1660, '2025-03-06 20:05:54.000000'),
(2, '4fc4536f-01a9-42ab-8b54-00db76d3fc47', 1, 11, 'Samsung Galaxy S23', 'https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=800&auto=format&fit=crop,https://images.unsplash.com/photo-1579586337278-3befd40fd17a?w=800&auto=format&fit=crop,https://images.unsplash.com/photo-1434494878577-86c23bcb06b9?w=800&auto=format&fit=crop,/uploads/products/4fc4536f-01a9-42ab-8b54-00db76d3fc47/ea3774b2-a2ac-4519-aca0-303c154169ee.jpg', 'Flagship Android phone with great features', 899.99, 45, 849.99, 4.7, 0, 95, 1357, '2025-03-06 20:05:54.000000'),
(3, '4fc4536f-01a9-42ab-8b54-00db76d3fc47', 1, 11, 'HP Spectre x360', 'https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=800&auto=format&fit=crop,https://images.unsplash.com/photo-1583394838336-acd977736f90?w=800&auto=format&fit=crop,https://images.unsplash.com/photo-1487215078519-e21cc028cb29?w=800&auto=format&fit=crop,/uploads/products/4fc4536f-01a9-42ab-8b54-00db76d3fc47/2b952608-b86f-4ffc-8def-523f59fb82f2.jpg', 'Premium convertible laptop with 4K display', 1299.99, 30, 1199.99, 4.6, 0, 75, 1055, '2025-03-06 20:05:54.000000'),
(4, '4fc4536f-01a9-42ab-8b54-00db76d3fc47', 1, 11, 'Nike Air Max', 'https://images.unsplash.com/photo-1526170375885-4d8ecf77b99f?w=800&auto=format&fit=crop,https://images.unsplash.com/photo-1502920917128-1aa500764cbd?w=800&auto=format&fit=crop,https://images.unsplash.com/photo-1581591524425-c7e0978865fc?w=800&auto=format&fit=crop', 'Comfortable and stylish running shoes', 129.99, 77, 109.99, 4.5, 1, 250, 3153, '2025-03-06 20:05:54.000000'),
(6, '4fc4536f-01a9-42ab-8b54-00db76d3fc47', 1, 12, 'Sony Smart TV', 'https://images.unsplash.com/photo-1585386959984-a4155224a1ad?w=800&auto=format&fit=crop,https://images.unsplash.com/photo-1592945403244-b3faa7b3a4c4?w=800&auto=format&fit=crop,https://images.unsplash.com/photo-1594035910387-fea47794261f?w=800&auto=format&fit=crop', '65-inch 4K OLED Smart TV', 1999.99, 18, 1899.99, 4.9, 0, 45, 952, '2025-03-06 20:05:54.000000'),
(7, '4fc4536f-01a9-42ab-8b54-00db76d3fc47', 4, 12, 'LG Refrigerator', 'https://images.unsplash.com/photo-1546868871-7041f2a55e12?w=800&auto=format&fit=crop,https://images.unsplash.com/photo-1592750475338-74b7b21085ab?w=800&auto=format&fit=crop', 'Smart fridge with door-in-door', 2499.99, 8, 2299.99, 4.7, 0, 30, 732, '2025-03-06 20:05:54.000000'),
(8, '4fc4536f-01a9-42ab-8b54-00db76d3fc47', 4, 13, 'Nike Yoga Mat', 'https://images.unsplash.com/photo-1560343090-f0409e92791a?w=800&auto=format&fit=crop,https://images.unsplash.com/photo-1496181133206-80ce9b88a853?w=800&auto=format&fit=crop,https://images.unsplash.com/photo-1525547719571-a2d4ac8945e2?w=800&auto=format&fit=crop', 'Premium yoga mat with carrying strap', 49.99, 119, 44.99, 4.3, 1, 320, 4626, '2025-03-06 20:05:54.000000'),
(13, '2f69999b-9ca1-4fff-ac40-424d89540e41', 0, NULL, 'fghfghfg', '/uploads/products/2f69999b-9ca1-4fff-ac40-424d89540e41/a03339b2-05bf-4afb-8abd-3d8351257c89.jpg,/uploads/products/2f69999b-9ca1-4fff-ac40-424d89540e41/6783d7c0-b8f1-480e-b157-7cc46a367101.jpg,/uploads/products/2f69999b-9ca1-4fff-ac40-424d89540e41/fd4c6184-0ccc-4110-93fe-f12441d10881.jpg', 'ghfghfgh', 55, 55, 54, 0, 1, 0, 51, '2025-04-07 03:33:10.120297'),
(14, 'e3fb90a6-cc76-403a-90b8-17a96f8ee863', 8, 14, 'he', '/uploads/products/e3fb90a6-cc76-403a-90b8-17a96f8ee863/0ced2c9e-a331-4e66-a045-ff94400d4f67.jpg,/uploads/products/e3fb90a6-cc76-403a-90b8-17a96f8ee863/1377e850-907b-4614-a05a-cb1b124bf215.jpg,/uploads/products/e3fb90a6-cc76-403a-90b8-17a96f8ee863/2c3e0e42-d44a-4e2c-8550-79f34beb2930.jpg', 'he', 22, 55, 11, 0, 1, 0, 6, '2025-06-10 08:11:05.156387');

-- --------------------------------------------------------

--
-- Table structure for table `reviews`
--

CREATE TABLE `reviews` (
  `Id` int(11) NOT NULL,
  `ProductId` int(11) NOT NULL,
  `UserId` int(11) NOT NULL,
  `Rating` int(11) NOT NULL,
  `Comment` longtext NOT NULL,
  `CreatedAt` datetime(6) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `reviews`
--

INSERT INTO `reviews` (`Id`, `ProductId`, `UserId`, `Rating`, `Comment`, `CreatedAt`) VALUES
(1, 1, 1, 5, 'Amazing phone! The camera quality is outstanding.', '2025-03-06 20:05:54.000000'),
(2, 2, 2, 4, 'Great Android experience, battery life could be better.', '2025-03-06 20:05:54.000000'),
(3, 3, 5, 5, 'Perfect laptop for both work and entertainment.', '2025-03-06 20:05:54.000000'),
(4, 4, 1, 4, 'Very comfortable for running, good air cushioning.', '2025-03-06 20:05:54.000000'),
(5, 5, 3, 4, 'Beautiful dress, fits perfectly.', '2025-03-06 20:05:54.000000'),
(6, 6, 2, 5, 'Incredible picture quality, smart features work great.', '2025-03-06 20:05:54.000000'),
(7, 7, 4, 5, 'Energy efficient and lots of storage space.', '2025-03-06 20:05:54.000000'),
(8, 8, 3, 4, 'Good quality mat, nice thickness for comfort.', '2025-03-06 20:05:54.000000'),
(9, 9, 5, 5, 'Perfect weight set for home workouts.', '2025-03-06 20:05:54.000000'),
(10, 10, 4, 4, 'Great shoes for daily running sessions.', '2025-03-06 20:05:54.000000');

-- --------------------------------------------------------

--
-- Table structure for table `__efmigrationshistory`
--

CREATE TABLE `__efmigrationshistory` (
  `MigrationId` varchar(150) NOT NULL,
  `ProductVersion` varchar(32) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Indexes for dumped tables
--

--
-- Indexes for table `addresses`
--
ALTER TABLE `addresses`
  ADD PRIMARY KEY (`Id`);

--
-- Indexes for table `aspnetroleclaims`
--
ALTER TABLE `aspnetroleclaims`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_AspNetRoleClaims_RoleId` (`RoleId`);

--
-- Indexes for table `aspnetroles`
--
ALTER TABLE `aspnetroles`
  ADD PRIMARY KEY (`Id`),
  ADD UNIQUE KEY `RoleNameIndex` (`NormalizedName`);

--
-- Indexes for table `aspnetuserclaims`
--
ALTER TABLE `aspnetuserclaims`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_AspNetUserClaims_UserId` (`UserId`);

--
-- Indexes for table `aspnetuserlogins`
--
ALTER TABLE `aspnetuserlogins`
  ADD PRIMARY KEY (`LoginProvider`,`ProviderKey`),
  ADD KEY `IX_AspNetUserLogins_UserId` (`UserId`);

--
-- Indexes for table `aspnetuserroles`
--
ALTER TABLE `aspnetuserroles`
  ADD PRIMARY KEY (`UserId`,`RoleId`),
  ADD KEY `IX_AspNetUserRoles_RoleId` (`RoleId`);

--
-- Indexes for table `aspnetusers`
--
ALTER TABLE `aspnetusers`
  ADD PRIMARY KEY (`Id`),
  ADD UNIQUE KEY `UserNameIndex` (`NormalizedUserName`),
  ADD KEY `EmailIndex` (`NormalizedEmail`);

--
-- Indexes for table `aspnetusertokens`
--
ALTER TABLE `aspnetusertokens`
  ADD PRIMARY KEY (`UserId`,`LoginProvider`,`Name`);

--
-- Indexes for table `banners`
--
ALTER TABLE `banners`
  ADD PRIMARY KEY (`Id`);

--
-- Indexes for table `brands`
--
ALTER TABLE `brands`
  ADD PRIMARY KEY (`Id`);

--
-- Indexes for table `cartitems`
--
ALTER TABLE `cartitems`
  ADD PRIMARY KEY (`Id`);

--
-- Indexes for table `categories`
--
ALTER TABLE `categories`
  ADD PRIMARY KEY (`Id`);

--
-- Indexes for table `orders`
--
ALTER TABLE `orders`
  ADD PRIMARY KEY (`Id`);

--
-- Indexes for table `products`
--
ALTER TABLE `products`
  ADD PRIMARY KEY (`Id`);

--
-- Indexes for table `reviews`
--
ALTER TABLE `reviews`
  ADD PRIMARY KEY (`Id`);

--
-- Indexes for table `__efmigrationshistory`
--
ALTER TABLE `__efmigrationshistory`
  ADD PRIMARY KEY (`MigrationId`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `addresses`
--
ALTER TABLE `addresses`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=15;

--
-- AUTO_INCREMENT for table `aspnetroleclaims`
--
ALTER TABLE `aspnetroleclaims`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `aspnetuserclaims`
--
ALTER TABLE `aspnetuserclaims`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `banners`
--
ALTER TABLE `banners`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=7;

--
-- AUTO_INCREMENT for table `brands`
--
ALTER TABLE `brands`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=30;

--
-- AUTO_INCREMENT for table `cartitems`
--
ALTER TABLE `cartitems`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=56;

--
-- AUTO_INCREMENT for table `categories`
--
ALTER TABLE `categories`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT for table `orders`
--
ALTER TABLE `orders`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=37;

--
-- AUTO_INCREMENT for table `products`
--
ALTER TABLE `products`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=15;

--
-- AUTO_INCREMENT for table `reviews`
--
ALTER TABLE `reviews`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `aspnetroleclaims`
--
ALTER TABLE `aspnetroleclaims`
  ADD CONSTRAINT `FK_AspNetRoleClaims_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `aspnetroles` (`Id`) ON DELETE CASCADE;

--
-- Constraints for table `aspnetuserclaims`
--
ALTER TABLE `aspnetuserclaims`
  ADD CONSTRAINT `FK_AspNetUserClaims_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE;

--
-- Constraints for table `aspnetuserlogins`
--
ALTER TABLE `aspnetuserlogins`
  ADD CONSTRAINT `FK_AspNetUserLogins_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE;

--
-- Constraints for table `aspnetuserroles`
--
ALTER TABLE `aspnetuserroles`
  ADD CONSTRAINT `FK_AspNetUserRoles_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `aspnetroles` (`Id`) ON DELETE CASCADE,
  ADD CONSTRAINT `FK_AspNetUserRoles_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE;

--
-- Constraints for table `aspnetusertokens`
--
ALTER TABLE `aspnetusertokens`
  ADD CONSTRAINT `FK_AspNetUserTokens_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `aspnetusers` (`Id`) ON DELETE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
