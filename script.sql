
SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- ----------------------------
-- Table structure for prospects
-- ----------------------------
DROP TABLE IF EXISTS `prospects`;
CREATE TABLE `prospects`  (
  `idProspect` int(11) NOT NULL AUTO_INCREMENT,
  `nom` varchar(50) CHARACTER SET latin1 COLLATE latin1_swedish_ci NULL DEFAULT NULL,
  `prenom` varchar(50) CHARACTER SET latin1 COLLATE latin1_swedish_ci NULL DEFAULT NULL,
  `telephone` varchar(50) CHARACTER SET latin1 COLLATE latin1_swedish_ci NULL DEFAULT NULL,
  `dateImport` varchar(50) CHARACTER SET latin1 COLLATE latin1_swedish_ci NULL DEFAULT NULL,
  `idStatus` int(11) NULL DEFAULT NULL,
  PRIMARY KEY (`idProspect`) USING BTREE,
  UNIQUE INDEX `telephone`(`telephone`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 17 CHARACTER SET = latin1 COLLATE = latin1_swedish_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for provenir
-- ----------------------------
DROP TABLE IF EXISTS `provenir`;
CREATE TABLE `provenir`  (
  `idProspect` int(11) NOT NULL,
  `idSource` int(11) NOT NULL,
  PRIMARY KEY (`idProspect`, `idSource`) USING BTREE,
  INDEX `idSource`(`idSource`) USING BTREE,
  CONSTRAINT `provenir_ibfk_1` FOREIGN KEY (`idProspect`) REFERENCES `prospects` (`idProspect`) ON DELETE CASCADE ON UPDATE RESTRICT,
  CONSTRAINT `provenir_ibfk_2` FOREIGN KEY (`idSource`) REFERENCES `sources` (`idSource`) ON DELETE CASCADE ON UPDATE RESTRICT
) ENGINE = InnoDB CHARACTER SET = latin1 COLLATE = latin1_swedish_ci ROW_FORMAT = Dynamic;

-- ----------------------------
-- Table structure for sources
-- ----------------------------
DROP TABLE IF EXISTS `sources`;
CREATE TABLE `sources`  (
  `idSource` int(11) NOT NULL AUTO_INCREMENT,
  `Nom` varchar(50) CHARACTER SET latin1 COLLATE latin1_swedish_ci NULL DEFAULT NULL,
  PRIMARY KEY (`idSource`) USING BTREE,
  UNIQUE INDEX `Nom`(`Nom`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 21 CHARACTER SET = latin1 COLLATE = latin1_swedish_ci ROW_FORMAT = Dynamic;

SET FOREIGN_KEY_CHECKS = 1;
