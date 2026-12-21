-- Export control system: stage 1 schema, MySQL 9.5.
-- UTF-8. No application records or MySQL accounts. Import into a new empty database.
SET NAMES utf8mb4;
SET @nir4_saved_fk = @@FOREIGN_KEY_CHECKS;
SET @nir4_saved_sql_mode = @@sql_mode;
SET @nir4_saved_collation = @@collation_connection;
SET FOREIGN_KEY_CHECKS = 0;

CREATE TABLE `author` (
  `author_id` int NOT NULL AUTO_INCREMENT,
  `natperson_id` int DEFAULT NULL,
  PRIMARY KEY (`author_id`),
  UNIQUE KEY `uk_natperson` (`natperson_id`),
  CONSTRAINT `author_ibfk_1` FOREIGN KEY (`natperson_id`) REFERENCES `natural_person` (`natperson_id`) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE `author_material` (
  `author_id` int NOT NULL,
  `material_id` int NOT NULL,
  PRIMARY KEY (`author_id`,`material_id`),
  KEY `material_id` (`material_id`),
  CONSTRAINT `author_material_ibfk_1` FOREIGN KEY (`author_id`) REFERENCES `author` (`author_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `author_material_ibfk_2` FOREIGN KEY (`material_id`) REFERENCES `materials` (`material_id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE `conclusion_act` (
  `start_date` date NOT NULL,
  `end_date` date DEFAULT NULL,
  `text` text,
  `conclusion` text,
  `act` text,
  PRIMARY KEY (`start_date`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE `ec_check` (
  `ec_check_id` int NOT NULL AUTO_INCREMENT,
  `material_id` int NOT NULL,
  `result` enum('0','+','-') DEFAULT '0',
  `date_start` date DEFAULT NULL,
  `date_end` date DEFAULT NULL,
  PRIMARY KEY (`ec_check_id`),
  UNIQUE KEY `uk_ec_check_material` (`material_id`),
  CONSTRAINT `ec_check_ibfk_1` FOREIGN KEY (`material_id`) REFERENCES `materials` (`material_id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE `ec_commission` (
  `ec_commission_id` int NOT NULL AUTO_INCREMENT,
  `material_id` int DEFAULT NULL,
  `ec_check_id` int DEFAULT NULL,
  `ec_id` int NOT NULL,
  `protocol_number` int DEFAULT NULL,
  `date` date DEFAULT NULL,
  PRIMARY KEY (`ec_commission_id`),
  UNIQUE KEY `uk_ec_commission_material_ec` (`material_id`,`ec_id`),
  KEY `ec_check_id` (`ec_check_id`),
  KEY `ec_id` (`ec_id`),
  CONSTRAINT `ec_commission_ibfk_2` FOREIGN KEY (`ec_check_id`) REFERENCES `ec_check` (`ec_check_id`) ON DELETE SET NULL ON UPDATE CASCADE,
  CONSTRAINT `ec_commission_ibfk_3` FOREIGN KEY (`ec_id`) REFERENCES `ec_sections` (`ec_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `fk_ec_comm_material` FOREIGN KEY (`material_id`) REFERENCES `materials` (`material_id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE `ec_role` (
  `ec_role_id` int NOT NULL AUTO_INCREMENT,
  `natperson_post_id` int NOT NULL,
  `ec_role_type_id` int DEFAULT NULL,
  `ec_id` int NOT NULL,
  `date_start` date DEFAULT NULL,
  `date_end` date DEFAULT NULL,
  PRIMARY KEY (`ec_role_id`),
  UNIQUE KEY `uk_ec_role_date` (`natperson_post_id`,`ec_id`,`date_start`),
  KEY `ec_role_type_id` (`ec_role_type_id`),
  KEY `ec_id` (`ec_id`),
  CONSTRAINT `ec_role_ibfk_1` FOREIGN KEY (`natperson_post_id`) REFERENCES `natperson_post` (`natperson_post_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `ec_role_ibfk_2` FOREIGN KEY (`ec_role_type_id`) REFERENCES `ec_role_types` (`ec_role_type_id`) ON DELETE SET NULL ON UPDATE CASCADE,
  CONSTRAINT `ec_role_ibfk_3` FOREIGN KEY (`ec_id`) REFERENCES `ec_sections` (`ec_id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE `ec_role_in_commission` (
  `ec_commission_id` int NOT NULL,
  `ec_role_id` int NOT NULL,
  PRIMARY KEY (`ec_commission_id`,`ec_role_id`),
  KEY `ec_role_id` (`ec_role_id`),
  CONSTRAINT `ec_role_in_commission_ibfk_1` FOREIGN KEY (`ec_commission_id`) REFERENCES `ec_commission` (`ec_commission_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `ec_role_in_commission_ibfk_2` FOREIGN KEY (`ec_role_id`) REFERENCES `ec_role` (`ec_role_id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE `ec_role_types` (
  `ec_role_type_id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(45) NOT NULL,
  PRIMARY KEY (`ec_role_type_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE `ec_sections` (
  `ec_id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(45) NOT NULL,
  PRIMARY KEY (`ec_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE `material_types` (
  `material_type_id` int NOT NULL AUTO_INCREMENT,
  `type_name` varchar(45) NOT NULL,
  PRIMARY KEY (`material_type_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE `materials` (
  `material_id` int NOT NULL AUTO_INCREMENT,
  `material_type_id` int NOT NULL,
  `heading` varchar(255) DEFAULT NULL,
  `date_receipt` date DEFAULT NULL,
  `date_official` date DEFAULT NULL,
  `link` varchar(500) DEFAULT NULL,
  `additional_authors` varchar(255) DEFAULT NULL,
  `field` varchar(500) DEFAULT NULL,
  `jname` varchar(500) DEFAULT NULL,
  `pages` int DEFAULT '0',
  `fig` int DEFAULT '0',
  PRIMARY KEY (`material_id`),
  KEY `material_type_id` (`material_type_id`),
  CONSTRAINT `materials_ibfk_1` FOREIGN KEY (`material_type_id`) REFERENCES `material_types` (`material_type_id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE `natperson_post` (
  `natperson_post_id` int NOT NULL AUTO_INCREMENT,
  `natperson_id` int NOT NULL,
  `post_id` int NOT NULL,
  `date_start` date DEFAULT (curdate()),
  `date_end` date DEFAULT NULL,
  PRIMARY KEY (`natperson_post_id`),
  UNIQUE KEY `uk_natperson_post_active` (`natperson_id`,`post_id`),
  KEY `post_id` (`post_id`),
  CONSTRAINT `natperson_post_ibfk_1` FOREIGN KEY (`natperson_id`) REFERENCES `natural_person` (`natperson_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `natperson_post_ibfk_2` FOREIGN KEY (`post_id`) REFERENCES `post` (`post_id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE `natural_person` (
  `natperson_id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(45) DEFAULT NULL,
  `surname` varchar(45) DEFAULT NULL,
  `patronymic` varchar(45) DEFAULT NULL,
  `login` varchar(45) DEFAULT NULL,
  `password` varchar(255) DEFAULT NULL,
  PRIMARY KEY (`natperson_id`),
  UNIQUE KEY `login` (`login`),
  UNIQUE KEY `uk_login` (`login`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE `post` (
  `post_id` int NOT NULL AUTO_INCREMENT,
  `post_name` varchar(45) NOT NULL,
  `division` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`post_id`),
  UNIQUE KEY `uk_post_name_division` (`post_name`,`division`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE `vkek_check` (
  `vkek_check_id` int NOT NULL AUTO_INCREMENT,
  `material_id` int NOT NULL,
  `result` enum('0','+','-') DEFAULT '0',
  `date_start` date DEFAULT NULL,
  `date_end` date DEFAULT NULL,
  PRIMARY KEY (`vkek_check_id`),
  UNIQUE KEY `uk_vkek_check_material` (`material_id`),
  CONSTRAINT `vkek_check_ibfk_1` FOREIGN KEY (`material_id`) REFERENCES `materials` (`material_id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE `vkek_commission` (
  `vkek_commission_id` int NOT NULL AUTO_INCREMENT,
  `material_id` int DEFAULT NULL,
  `vkek_check_id` int DEFAULT NULL,
  `vkek_id` int NOT NULL,
  `act_number` int DEFAULT NULL,
  `protocol_number` int DEFAULT NULL,
  `date` date DEFAULT NULL,
  PRIMARY KEY (`vkek_commission_id`),
  UNIQUE KEY `uk_vkek_commission_material_vkek` (`material_id`,`vkek_id`),
  KEY `vkek_check_id` (`vkek_check_id`),
  KEY `vkek_id` (`vkek_id`),
  CONSTRAINT `fk_vkek_comm_material` FOREIGN KEY (`material_id`) REFERENCES `materials` (`material_id`) ON DELETE CASCADE,
  CONSTRAINT `vkek_commission_ibfk_2` FOREIGN KEY (`vkek_check_id`) REFERENCES `vkek_check` (`vkek_check_id`) ON DELETE SET NULL ON UPDATE CASCADE,
  CONSTRAINT `vkek_commission_ibfk_3` FOREIGN KEY (`vkek_id`) REFERENCES `vkek_groups` (`vkek_id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE `vkek_control_lists` (
  `list_id` int NOT NULL AUTO_INCREMENT,
  `list_text` longtext COLLATE utf8mb4_unicode_ci,
  `date_start` date NOT NULL,
  `date_end` date DEFAULT NULL,
  PRIMARY KEY (`list_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `vkek_groups` (
  `vkek_id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(45) NOT NULL,
  PRIMARY KEY (`vkek_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE `vkek_role` (
  `vkek_role_id` int NOT NULL AUTO_INCREMENT,
  `natperson_post_id` int NOT NULL,
  `vkek_role_type_id` int DEFAULT NULL,
  `vkek_id` int NOT NULL,
  `date_start` date DEFAULT NULL,
  `date_end` date DEFAULT NULL,
  PRIMARY KEY (`vkek_role_id`),
  UNIQUE KEY `uk_vkek_role_date` (`natperson_post_id`,`vkek_id`,`date_start`),
  KEY `vkek_role_type_id` (`vkek_role_type_id`),
  KEY `vkek_id` (`vkek_id`),
  CONSTRAINT `vkek_role_ibfk_1` FOREIGN KEY (`natperson_post_id`) REFERENCES `natperson_post` (`natperson_post_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `vkek_role_ibfk_2` FOREIGN KEY (`vkek_role_type_id`) REFERENCES `vkek_role_types` (`vkek_role_type_id`) ON DELETE SET NULL ON UPDATE CASCADE,
  CONSTRAINT `vkek_role_ibfk_3` FOREIGN KEY (`vkek_id`) REFERENCES `vkek_groups` (`vkek_id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE `vkek_role_in_commission` (
  `vkek_commission_id` int NOT NULL,
  `vkek_role_id` int NOT NULL,
  PRIMARY KEY (`vkek_commission_id`,`vkek_role_id`),
  KEY `vkek_role_id` (`vkek_role_id`),
  CONSTRAINT `vkek_role_in_commission_ibfk_1` FOREIGN KEY (`vkek_commission_id`) REFERENCES `vkek_commission` (`vkek_commission_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `vkek_role_in_commission_ibfk_2` FOREIGN KEY (`vkek_role_id`) REFERENCES `vkek_role` (`vkek_role_id`) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

CREATE TABLE `vkek_role_types` (
  `vkek_role_type_id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(45) NOT NULL,
  PRIMARY KEY (`vkek_role_type_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `add_ec_check`(
    IN p_material_id INT,
    IN p_date_start DATE,
    IN p_date_end DATE,
    IN p_result CHAR(1)
)
BEGIN
    INSERT INTO ec_check (material_id, date_start, date_end, result)
    VALUES (p_material_id, p_date_start, p_date_end, p_result);
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `add_ec_role`(
    IN a_natperson_post_id INT,
    IN b_ec_role_type_id INT,
    IN c_ec_id INT,
    IN d_date_start DATE,
    IN e_date_end DATE
)
BEGIN
    INSERT INTO ec_role (natperson_post_id, ec_role_type_id, ec_id, date_start, date_end)
    VALUES (
        a_natperson_post_id,
        b_ec_role_type_id,
        c_ec_id,
        COALESCE(d_date_start, CURDATE()),
        e_date_end
    );
    
    SELECT CONCAT('Роль ЭК успешно добавлена. ID: ', LAST_INSERT_ID()) AS result;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `add_ec_role1`(
    IN a_natperson_post_id INT,
    IN b_ec_role_type_id INT,
    IN c_ec_id INT,
    IN d_date_start DATE,
    IN e_date_end DATE
)
BEGIN
    SET @start_date = COALESCE(d_date_start, CURDATE());

    UPDATE ec_role 
    SET date_end = DATE_SUB(@start_date, INTERVAL 1 DAY)
    WHERE ec_id = c_ec_id
      AND date_end IS NULL 
      AND date_start < @start_date;

    INSERT INTO ec_role (natperson_post_id, ec_role_type_id, ec_id, date_start, date_end)
    VALUES (
        a_natperson_post_id,
        b_ec_role_type_id,
        c_ec_id,
        @start_date,
        e_date_end
    );
    
    SELECT CONCAT('Роль ЭК успешно добавлена. ID: ', LAST_INSERT_ID()) AS result;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `add_material`(
    IN p_type_id INT, 
    IN p_heading VARCHAR(255), 
    IN p_link VARCHAR(500),
    IN p_date_receipt DATE, 
    IN p_date_official DATE, 
    IN p_author_id INT,
    IN p_additional_authors VARCHAR(255)
)
BEGIN
    DECLARE author_exists INT DEFAULT 0;
    DECLARE new_material_id INT;

    INSERT INTO materials (material_type_id, heading, link, date_receipt, date_official, additional_authors)
    VALUES (p_type_id, p_heading, p_link, p_date_receipt, p_date_official, p_additional_authors);

    SET new_material_id = LAST_INSERT_ID();

    IF p_author_id IS NOT NULL THEN
        SELECT COUNT(*) INTO author_exists FROM author WHERE author_id = p_author_id;
        
        IF author_exists > 0 THEN
            INSERT INTO author_material (author_id, material_id) 
            VALUES (p_author_id, new_material_id);
        END IF;
    END IF;
END ;;
DELIMITER ;

SET collation_connection = utf8mb4_0900_ai_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `add_material1`(
    IN p_type_id INT, 
    IN p_heading VARCHAR(255), 
    IN p_link VARCHAR(500),
    IN p_date_receipt DATE, 
    IN p_date_official DATE, 
    IN p_additional_authors VARCHAR(255),
    IN p_field VARCHAR(500),
    IN p_jname VARCHAR(500),
    IN p_pages INT,
    IN p_fig INT
)
BEGIN
    INSERT INTO materials (material_type_id, heading, link, date_receipt, date_official, additional_authors, field, jname, pages, fig)
    VALUES (p_type_id, p_heading, p_link, p_date_receipt, p_date_official, p_additional_authors, p_field, p_jname, p_pages, p_fig);
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `add_material_author`(
    IN p_material_id INT,
    IN p_author_id INT
)
BEGIN
    INSERT INTO author_material (material_id, author_id) VALUES (p_material_id, p_author_id);
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `add_role_to_ec_commission`(
    IN commission_id INT,
    IN role_id INT
)
BEGIN
    INSERT INTO ec_role_in_commission (ec_commission_id, ec_role_id)
    VALUES (commission_id, role_id);
    
    SELECT 'Роль добавлена в комиссию ЭК' AS result;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `add_role_to_vkek_commission`(
    IN commission_id INT,
    IN role_id INT
)
BEGIN
    INSERT INTO vkek_role_in_commission (vkek_commission_id, vkek_role_id)
    VALUES (commission_id, role_id);
    
    SELECT 'Роль добавлена в комиссию ВКЭК' AS result;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `add_vkek_check`(
    IN p_material_id INT,
    IN p_date_start DATE,
    IN p_date_end DATE,
    IN p_result CHAR(1)
)
BEGIN
    INSERT INTO vkek_check (material_id, date_start, date_end, result)
    VALUES (p_material_id, p_date_start, p_date_end, p_result);
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `add_vkek_role`(
    IN a_natperson_post_id INT,
    IN b_vkek_role_type_id INT,
    IN c_vkek_id INT,
    IN d_date_start DATE
)
BEGIN
    INSERT INTO vkek_role (natperson_post_id, vkek_role_type_id, vkek_id, date_start, date_end)
    VALUES (
        a_natperson_post_id,
        b_vkek_role_type_id,
        c_vkek_id,
        COALESCE(d_date_start, CURDATE()),
        NULL
    );
    
    SELECT CONCAT('Роль ВКЭК успешно добавлена. ID: ', LAST_INSERT_ID()) AS result;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `add_vkek_role1`(
    IN p_natperson_post_id INT,
    IN p_role_type_id INT,
    IN p_vkek_group_id INT,
    IN p_date_start DATE,
    IN p_date_end DATE
)
BEGIN
    SET @start_date = COALESCE(p_date_start, CURDATE());

    UPDATE vkek_role 
    SET date_end = DATE_SUB(@start_date, INTERVAL 1 DAY)
    WHERE vkek_id = p_vkek_group_id
      AND date_end IS NULL 
      AND date_start < @start_date;

    INSERT INTO vkek_role (natperson_post_id, vkek_role_type_id, vkek_id, date_start, date_end)
    VALUES (
        p_natperson_post_id,
        p_role_type_id,
        p_vkek_group_id,
        @start_date,
        p_date_end
    );
    
    SELECT CONCAT('Роль ВКЭК успешно добавлена. ID: ', LAST_INSERT_ID()) AS result;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `assign_post_to_person`(
    IN a_natperson_id INT, 
    IN b_post_id INT,
    IN c_date_start DATE
)
BEGIN
    INSERT INTO natperson_post (natperson_id, post_id, date_start, date_end)
    VALUES (
        a_natperson_id, 
        b_post_id, 
        COALESCE(c_date_start, CURDATE()), 
        NULL
    );
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `clear_ec_commission_roles`(IN p_commission_id INT)
BEGIN
    DELETE FROM ec_role_in_commission WHERE ec_commission_id = p_commission_id;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `clear_material_authors`(IN p_material_id INT)
BEGIN
    DELETE FROM author_material WHERE material_id = p_material_id;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `clear_vkek_commission_roles`(IN p_commission_id INT)
BEGIN
    DELETE FROM vkek_role_in_commission WHERE vkek_commission_id = p_commission_id;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `create_ec_check`(
  IN a_material_id INT,
  IN b_result CHAR(1),
  IN c_date_start DATE,
  IN d_date_end DATE
)
BEGIN
  DECLARE v_date_in_range INT DEFAULT 0;
  
  IF d_date_end IS NOT NULL THEN
    SELECT COUNT(*) INTO v_date_in_range
    FROM conclusion_act 
    WHERE start_date <= d_date_end 
      AND (end_date IS NULL OR end_date >= d_date_end);
    
    IF v_date_in_range = 0 THEN
      SELECT 'Ошибка: дата окончания не входит в допустимый диапазон' AS result;
    ELSE
      INSERT INTO ec_check (material_id, result, date_start, date_end)
      VALUES (a_material_id, b_result, c_date_start, d_date_end);
      
      SELECT CONCAT('Проверка ЭК успешно создана. ID: ', LAST_INSERT_ID()) AS result;
    END IF;
  ELSE
    INSERT INTO ec_check (material_id, result, date_start, date_end)
    VALUES (a_material_id, b_result, c_date_start, d_date_end);
    
    SELECT CONCAT('Проверка ЭК успешно создана. ID: ', LAST_INSERT_ID()) AS result;
  END IF;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `create_ec_commission`(
    IN p_material_id INT,
    IN p_ec_check_id INT,
    IN p_ec_section_id INT,
    IN p_protocol_number INT,
    IN p_commission_date DATE
)
BEGIN
    DECLARE v_commission_id INT;
    
    INSERT INTO ec_commission (material_id, ec_check_id, ec_id, protocol_number, date)
    VALUES (p_material_id, p_ec_check_id, p_ec_section_id, p_protocol_number, p_commission_date);
    
    SET v_commission_id = LAST_INSERT_ID();
    
    SELECT CONCAT('Комиссия ЭК успешно создана. ID: ', v_commission_id) AS result;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `create_vkek_check`(
  IN a_material_id INT,
  IN b_result CHAR(1),
  IN c_date_start DATE,
  IN d_date_end DATE
)
BEGIN
  DECLARE v_date_in_range INT DEFAULT 0;
  
  IF d_date_end IS NOT NULL THEN
    SELECT COUNT(*) INTO v_date_in_range
    FROM conclusion_act 
    WHERE start_date <= d_date_end 
      AND (end_date IS NULL OR end_date >= d_date_end);
    
    IF v_date_in_range = 0 THEN
      SELECT 'Ошибка: дата окончания не входит в допустимый диапазон' AS result;
    ELSE
      INSERT INTO vkek_check (material_id, result, date_start, date_end)
      VALUES (a_material_id, b_result, c_date_start, d_date_end);
      SELECT CONCAT('Проверка ВКЭК успешно создана. ID: ', LAST_INSERT_ID()) AS result;
    END IF;
  ELSE
    INSERT INTO vkek_check (material_id, result, date_start, date_end)
    VALUES (a_material_id, b_result, c_date_start, d_date_end);
    SELECT CONCAT('Проверка ВКЭК успешно создана. ID: ', LAST_INSERT_ID()) AS result;
  END IF;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `create_vkek_commission`(
    IN p_material_id INT,
    IN p_vkek_check_id INT,
    IN p_vkek_group_id INT,
    IN p_act_number INT,
    IN p_protocol_number INT,
    IN p_commission_date DATE
)
BEGIN
    DECLARE v_commission_id INT;
    
    INSERT INTO vkek_commission (material_id, vkek_check_id, vkek_id, act_number, protocol_number, date)
    VALUES (p_material_id, p_vkek_check_id, p_vkek_group_id, p_act_number, p_protocol_number, p_commission_date);
    
    SET v_commission_id = LAST_INSERT_ID();
    
    SELECT CONCAT('Комиссия ВКЭК успешно создана. ID: ', v_commission_id) AS result;
END ;;
DELIMITER ;

SET collation_connection = utf8mb4_0900_ai_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `delete_ec_check`(IN p_check_id INT)
BEGIN
    DELETE FROM ec_check WHERE ec_check_id = p_check_id;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `delete_ec_commission`(IN p_id INT)
BEGIN
    DELETE FROM ec_commission WHERE ec_commission_id = p_id;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `delete_material`(IN a INT)
BEGIN
DELETE FROM materials WHERE material_id = a;
END ;;
DELIMITER ;

SET collation_connection = utf8mb4_0900_ai_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `delete_vkek_check`(IN p_check_id INT)
BEGIN
    DELETE FROM vkek_check WHERE vkek_check_id = p_check_id;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `delete_vkek_commission`(IN p_id INT)
BEGIN
    DELETE FROM vkek_commission WHERE vkek_commission_id = p_id;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `finish_ec_role`(
    IN p_role_id INT,
    IN p_date_end DATE
)
BEGIN
    DECLARE default_date DATE DEFAULT CURDATE();
    DECLARE v_current_date_end DATE;
    
    SELECT date_end INTO v_current_date_end
    FROM ec_role
    WHERE ec_role_id = p_role_id;
    
    IF v_current_date_end IS NULL THEN
        UPDATE ec_role 
        SET date_end = COALESCE(p_date_end, default_date)
        WHERE ec_role_id = p_role_id
        AND date_end IS NULL;
        
        SELECT CONCAT('Роль ЭК успешно завершена. Завершено ролей: ', ROW_COUNT()) AS result;
    ELSE
        SELECT 'Роль уже была завершена ранее' AS result;
    END IF;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `finish_vkek_role`(
    IN p_role_id INT,
    IN p_date_end DATE
)
BEGIN
    DECLARE default_date DATE DEFAULT CURDATE();
    DECLARE v_current_date_end DATE;

    SELECT date_end INTO v_current_date_end
    FROM vkek_role
    WHERE vkek_role_id = p_role_id;
    
    IF v_current_date_end IS NULL THEN
        UPDATE vkek_role 
        SET date_end = COALESCE(p_date_end, default_date)
        WHERE vkek_role_id = p_role_id
        AND date_end IS NULL;
        
        SELECT CONCAT('Роль ВКЭК успешно завершена. Завершено ролей: ', ROW_COUNT()) AS result;
    ELSE
        SELECT 'Роль уже была завершена ранее' AS result;
    END IF;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `get_commissions_for_ec_section`(IN a_ec_id INT)
BEGIN
  SELECT c.*, m.heading, ec.name AS ec_section
  FROM ec_commission c
  LEFT JOIN materials m ON c.material_id = m.material_id
  LEFT JOIN ec_sections ec ON c.ec_id = ec.ec_id
  WHERE c.ec_id = a_ec_id
  ORDER BY c.date DESC;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `get_commissions_for_ec_section1`(IN a_ec_id INT)
BEGIN
    SELECT * FROM ec_commission
    WHERE (a_ec_id IS NULL OR ec_id = a_ec_id);
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `get_commissions_for_vkek_group`(IN a_vkek_id INT)
BEGIN
  SELECT 
    vc.*,
    m.heading,
    vg.name AS vkek_group
  FROM vkek_commission vc
  LEFT JOIN materials m ON vc.material_id = m.material_id
  LEFT JOIN vkek_groups vg ON vc.vkek_id = vg.vkek_id
  WHERE vc.vkek_id = a_vkek_id
  ORDER BY vc.date DESC;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `get_commissions_for_vkek_group1`(IN a_vkek_id INT)
BEGIN
    SELECT * FROM vkek_commission
    WHERE (a_vkek_id IS NULL OR vkek_id = a_vkek_id);
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `get_ec_checks_by_date`(IN a_date_from DATE, IN b_date_to DATE)
BEGIN
SELECT ec.*, m.heading
FROM ec_check ec
JOIN materials m ON ec.material_id = m.material_id
WHERE (ec.date_start >= a_date_from)
AND (b_date_to IS NULL OR ec.date_end <= b_date_to OR (ec.date_end IS NULL AND b_date_to IS NOT NULL AND ec.date_start <= b_date_to))
ORDER BY ec.date_start DESC;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `get_ec_checks_by_material`(IN p_material_id INT)
BEGIN
    SELECT ec.ec_check_id, ec.result, ec.date_start, ec.date_end
    FROM ec_check ec
    WHERE ec.material_id = p_material_id;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `get_ec_checks_by_result`(IN a CHAR(1))
BEGIN
SELECT ec.*, m.heading
FROM ec_check ec
JOIN materials m ON ec.material_id  = m.material_id
WHERE (ec.result COLLATE utf8mb4_unicode_ci = a)
ORDER BY ec.date_start DESC;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `get_ec_checks_combined`(
    IN p_check_id INT,
    IN p_result CHAR(1),
    IN p_date_start DATE,
    IN p_date_end DATE
)
BEGIN
    SELECT 
        ec.*,
        m.heading
    FROM ec_check ec
    JOIN materials m ON ec.material_id = m.material_id
    WHERE 
        (p_check_id IS NULL OR ec.ec_check_id = p_check_id)
        
        AND (p_result IS NULL OR ec.result COLLATE utf8mb4_unicode_ci = p_result)
        
        AND (p_date_start IS NULL OR ec.date_start >= p_date_start)
        
        AND (p_date_end IS NULL 
             OR ec.date_start <= p_date_end
            ); 
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `get_ec_commissions_by_material`(IN p_material_id INT)
BEGIN
    SELECT ec.ec_commission_id, es.name AS section_name, ec.protocol_number, ec.date
    FROM ec_commission ec
    JOIN ec_sections es ON ec.ec_id = es.ec_id
    WHERE ec.material_id = p_material_id;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `get_ec_composition_by_date`(IN p_commission_id INT)
BEGIN
    SELECT 
        p.surname AS `Фамилия`, 
        p.name AS `Имя`, 
        p.patronymic AS `Отчество`, 
        rt.name AS `Роль`
    FROM ec_role_in_commission rc
    JOIN ec_role r ON rc.ec_role_id = r.ec_role_id
    JOIN natperson_post np ON r.natperson_post_id = np.natperson_post_id
    JOIN natural_person p ON np.natperson_id = p.natperson_id
    JOIN ec_role_types rt ON r.ec_role_type_id = rt.ec_role_type_id
    WHERE rc.ec_commission_id = p_commission_id;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `get_full_info_for_ec`()
BEGIN
SELECT 
    ROW_NUMBER() OVER (ORDER BY ec.date) AS 'N',
    ec.protocol_number AS 'Номер протокола',
    ec.date AS 'Дата в заключении',
    ec.date AS 'Дата когда принесли',
    es.name AS 'Название секции',
    m.heading AS 'Название статьи/материала',

    (SELECT CONCAT(np.name, ' ', np.surname, ' ', COALESCE(np.patronymic, ''))
     FROM ec_role_in_commission eric
     JOIN ec_role er ON eric.ec_role_id = er.ec_role_id
     JOIN natperson_post npp ON er.natperson_post_id = npp.natperson_post_id
     JOIN natural_person np ON npp.natperson_id = np.natperson_id
     WHERE eric.ec_commission_id = ec.ec_commission_id 
     AND er.ec_role_type_id = 1) AS 'Руководитель группы ЭК',

    (SELECT CONCAT(np.name, ' ', np.surname, ' ', COALESCE(np.patronymic, ''))
     FROM ec_role_in_commission eric
     JOIN ec_role er ON eric.ec_role_id = er.ec_role_id
     JOIN natperson_post npp ON er.natperson_post_id = npp.natperson_post_id
     JOIN natural_person np ON npp.natperson_id = np.natperson_id
     WHERE eric.ec_commission_id = ec.ec_commission_id 
     AND er.ec_role_type_id = 3) AS 'Эксперт группы',

    GROUP_CONCAT(DISTINCT CONCAT(auth_np.name, ' ', auth_np.surname, ' ', 
                COALESCE(auth_np.patronymic, '')) SEPARATOR ', ') AS 'Авторы'
FROM ec_commission ec
JOIN ec_sections es ON ec.ec_id = es.ec_id
LEFT JOIN materials m ON ec.material_id = m.material_id
LEFT JOIN author_material am ON m.material_id = am.material_id
LEFT JOIN author auth ON am.author_id = auth.author_id
LEFT JOIN natural_person auth_np ON auth.natperson_id = auth_np.natperson_id
GROUP BY ec.ec_commission_id, ec.protocol_number, ec.date, es.name, m.heading
ORDER BY ec.date;

END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `get_full_info_for_vcec`()
BEGIN
SELECT 
    ROW_NUMBER() OVER (ORDER BY vc.date) AS 'N',
    vc.protocol_number AS 'Номер протокола',
    vc.act_number AS 'Номер акта',
    vc.date AS 'Дата в заключении',
    vc.date AS 'Дата когда принесли',
    vg.name AS 'Название группы',
    m.heading AS 'Название статьи/материала',

    (SELECT CONCAT(np.name, ' ', np.surname, ' ', COALESCE(np.patronymic, ''))
     FROM vkek_role_in_commission vric
     JOIN vkek_role vr ON vric.vkek_role_id = vr.vkek_role_id
     JOIN natperson_post npp ON vr.natperson_post_id = npp.natperson_post_id
     JOIN natural_person np ON npp.natperson_id = np.natperson_id
     WHERE vric.vkek_commission_id = vc.vkek_commission_id 
     AND vr.vkek_role_type_id = 1) AS 'Руководитель группы ВКЭК',

    (SELECT CONCAT(np.name, ' ', np.surname, ' ', COALESCE(np.patronymic, ''))
     FROM vkek_role_in_commission vric
     JOIN vkek_role vr ON vric.vkek_role_id = vr.vkek_role_id
     JOIN natperson_post npp ON vr.natperson_post_id = npp.natperson_post_id
     JOIN natural_person np ON npp.natperson_id = np.natperson_id
     WHERE vric.vkek_commission_id = vc.vkek_commission_id 
     AND vr.vkek_role_type_id = 3) AS 'Эксперт группы',

    GROUP_CONCAT(DISTINCT CONCAT(auth_np.name, ' ', auth_np.surname, ' ', 
                COALESCE(auth_np.patronymic, '')) SEPARATOR ', ') AS 'Авторы'
FROM vkek_commission vc
JOIN vkek_groups vg ON vc.vkek_id = vg.vkek_id
LEFT JOIN materials m ON vc.material_id = m.material_id
LEFT JOIN author_material am ON m.material_id = am.material_id
LEFT JOIN author auth ON am.author_id = auth.author_id
LEFT JOIN natural_person auth_np ON auth.natperson_id = auth_np.natperson_id
GROUP BY vc.vkek_commission_id, vc.protocol_number, vc.act_number, 
         vc.date, vg.name, m.heading
ORDER BY vc.date;

END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `get_materials_by_type`(IN a INT)
BEGIN
SELECT m.*, mt.type_name
FROM materials m
JOIN material_types mt ON m.material_type_id = mt.material_type_id
WHERE mt.material_type_id = a
ORDER BY m.date_receipt DESC;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `get_materials_combined_search`(
    IN p_material_ids TEXT, 
    IN p_type_ids TEXT, 
    IN p_author_ids TEXT
)
BEGIN
    SELECT 
        m.material_id,
        m.heading AS 'Название',
        m.link AS 'Ссылка', 
        mt.type_name AS 'Тип материала',
        CONCAT_WS(', ', 
            GROUP_CONCAT(DISTINCT CONCAT(np.surname, ' ', np.name) SEPARATOR ', '), 
            m.additional_authors
        ) AS 'Авторы',
        m.date_receipt AS 'Дата поступления',
        m.date_official AS 'Официальная дата'
    FROM materials m
    JOIN material_types mt ON m.material_type_id = mt.material_type_id
    LEFT JOIN author_material am ON m.material_id = am.material_id
    LEFT JOIN author a ON am.author_id = a.author_id
    LEFT JOIN natural_person np ON a.natperson_id = np.natperson_id
    WHERE 
        (p_material_ids IS NULL OR p_material_ids = '' OR FIND_IN_SET(m.material_id, p_material_ids) > 0)
        AND (p_type_ids IS NULL OR p_type_ids = '' OR FIND_IN_SET(m.material_type_id, p_type_ids) > 0)
        AND (p_author_ids IS NULL OR p_author_ids = '' OR FIND_IN_SET(a.author_id, p_author_ids) > 0)
    GROUP BY m.material_id, m.heading, m.link, mt.type_name, m.date_receipt, m.date_official, m.additional_authors
    ORDER BY m.date_receipt DESC;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `get_person_by_id`(IN a INT)
BEGIN
    SELECT 
        natperson_id,
        name,
        surname,
        patronymic,
        login
    FROM natural_person
    WHERE natperson_id = a;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `get_results`(IN a INT)
BEGIN
SELECT 'EC' AS check_commission,
m.material_id,
m.heading,
ec.ec_check_id,
ec.result,
ec.date_start,
ec.date_end
FROM author a
JOIN author_material am ON a.author_id = am.author_id
JOIN materials m ON am.material_id = m.material_id
LEFT JOIN ec_check ec ON ec.material_id = m.material_id
WHERE a.natperson_id = a

UNION ALL

SELECT 'VKEK' AS check_commission,
m.material_id,
m.heading,
vkc.vkek_check_id,
vkc.result,
vkc.date_start,
vkc.date_end
FROM author a
JOIN author_material am ON a.author_id = am.author_id
JOIN materials m ON am.material_id = m.material_id
LEFT JOIN vkek_check vkc ON vkc.material_id = m.material_id
WHERE a.natperson_id = a

ORDER BY date_start DESC;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `get_vkek_checks_by_date`(IN a_date_from DATE, IN b_date_to DATE)
BEGIN
  SELECT vkc.*, m.heading
  FROM vkek_check vkc
  JOIN materials m ON vkc.material_id = m.material_id
  WHERE (vkc.date_start >= a_date_from)
  AND (b_date_to IS NULL OR vkc.date_end <= b_date_to OR (vkc.date_end IS NULL AND b_date_to IS NOT NULL AND vkc.date_start <= b_date_to))
  ORDER BY vkc.date_start DESC;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `get_vkek_checks_by_material`(IN p_material_id INT)
BEGIN
    SELECT v.vkek_check_id, v.result, v.date_start, v.date_end
    FROM vkek_check v
    WHERE v.material_id = p_material_id;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `get_vkek_checks_combined`(
    IN p_check_id INT,
    IN p_result CHAR(1),
    IN p_date_start DATE,
    IN p_date_end DATE
)
BEGIN
    SELECT 
        vkek.*,
        m.heading
    FROM vkek_check vkek
    JOIN materials m ON vkek.material_id = m.material_id
    WHERE 
        (p_check_id IS NULL OR vkek.vkek_check_id = p_check_id)
        
        AND (p_result IS NULL OR vkek.result COLLATE utf8mb4_unicode_ci = p_result)
        
        AND (p_date_start IS NULL OR vkek.date_start >= p_date_start)
        
        AND (p_date_end IS NULL 
             OR vkek.date_start <= p_date_end
            ); 
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `get_vkek_commissions_by_material`(IN p_material_id INT)
BEGIN
    SELECT vc.vkek_commission_id, vg.name AS group_name, vc.protocol_number, vc.date
    FROM vkek_commission vc
    JOIN vkek_groups vg ON vc.vkek_id = vg.vkek_id
    WHERE vc.material_id = p_material_id;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `get_vkek_composition_by_date`(IN p_commission_id INT)
BEGIN
    SELECT 
        p.surname AS `Фамилия`, 
        p.name AS `Имя`, 
        p.patronymic AS `Отчество`, 
        rt.name AS `Роль`
    FROM vkek_role_in_commission rc
    JOIN vkek_role r ON rc.vkek_role_id = r.vkek_role_id
    JOIN natperson_post np ON r.natperson_post_id = np.natperson_post_id
    JOIN natural_person p ON np.natperson_id = p.natperson_id
    JOIN vkek_role_types rt ON r.vkek_role_type_id = rt.vkek_role_type_id
    WHERE rc.vkek_commission_id = p_commission_id;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `remove_post_from_person`(
    IN a_natperson_id INT, 
    IN b_post_id INT,
    IN c_date_end DATE
)
BEGIN
    UPDATE natperson_post 
    SET date_end = COALESCE(c_date_end, CURDATE())
    WHERE natperson_id = a_natperson_id
    AND post_id = b_post_id
    AND date_end IS NULL;
    
    SELECT CONCAT('Должность завершена. Затронуто строк: ', ROW_COUNT()) AS result;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `remove_role_from_ec_commission`(
    IN commission_id INT,
    IN role_id INT
)
BEGIN
    DELETE FROM ec_role_in_commission 
    WHERE ec_commission_id = commission_id 
    AND ec_role_id = role_id;
    
    SELECT 'Роль удалена из комиссии ЭК' AS result;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `remove_role_from_vkek_commission`(
    IN commission_id INT,
    IN role_id INT
)
BEGIN
    DELETE FROM vkek_role_in_commission 
    WHERE vkek_commission_id = commission_id 
    AND vkek_role_id = role_id;
    
    SELECT 'Роль удалена из комиссии ВКЭК' AS result;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `search_persons_by_name`(IN a VARCHAR(100))
BEGIN
    SELECT 
        natperson_id,
        name,
        surname,
        patronymic,
        login
    FROM natural_person
    WHERE name COLLATE utf8mb4_unicode_ci LIKE CONCAT('%', a, '%')
       OR surname COLLATE utf8mb4_unicode_ci LIKE CONCAT('%', a, '%');
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `update_author`(
    IN p_author_id INT,
    IN p_natperson_id INT
)
BEGIN    
    UPDATE author 
    SET natperson_id = COALESCE(p_natperson_id, natperson_id)
    WHERE author_id = p_author_id;
    
    SELECT CONCAT('Автор обновлен. Затронуто строк: ', ROW_COUNT()) AS result;
    
    proc_exit: BEGIN END;
END ;;
DELIMITER ;

SET collation_connection = utf8mb4_0900_ai_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `update_ec_check`(
    IN p_check_id INT,
    IN p_material_id INT,
    IN p_date_start DATE,
    IN p_date_end DATE,
    IN p_result CHAR(1)
)
BEGIN
    UPDATE ec_check 
    SET material_id = p_material_id, 
        date_start = p_date_start, 
        date_end = p_date_end, 
        result = p_result
    WHERE ec_check_id = p_check_id;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `update_ec_commission`(
    IN p_commission_id INT,
    IN p_material_id INT,
    IN p_ec_check_id INT,
    IN p_ec_section_id INT,
    IN p_protocol_number INT,
    IN p_date DATE
)
BEGIN
    UPDATE ec_commission 
    SET 
        material_id = COALESCE(p_material_id, material_id),
        ec_check_id = COALESCE(p_ec_check_id, ec_check_id),
        ec_id = COALESCE(p_ec_section_id, ec_id),
        protocol_number = COALESCE(p_protocol_number, protocol_number),
        date = COALESCE(p_date, date)
    WHERE ec_commission_id = p_commission_id;
    
    SELECT CONCAT('Комиссия ЭК обновлена. Затронуто строк: ', ROW_COUNT()) AS result;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `update_ec_role`(
    IN p_role_id INT,
    IN p_role_type_id INT,
    IN p_ec_section_id INT,
    IN p_date_start DATE,
    IN p_date_end DATE
)
BEGIN
    UPDATE ec_role 
    SET 
        ec_role_type_id = COALESCE(p_role_type_id, ec_role_type_id),
        ec_id = COALESCE(p_ec_section_id, ec_id),
        date_start = COALESCE(p_date_start, date_start),
        date_end = COALESCE(p_date_end, date_end)
    WHERE ec_role_id = p_role_id;
    
    SELECT CONCAT('Роль ЭК обновлена. Затронуто строк: ', ROW_COUNT()) AS result;
END ;;
DELIMITER ;

SET collation_connection = utf8mb4_0900_ai_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `update_material`(
    IN p_material_id INT, 
    IN p_type_id INT, 
    IN p_heading VARCHAR(255),
    IN p_link VARCHAR(500), 
    IN p_date_receipt DATE, 
    IN p_date_official DATE,
    IN p_additional_authors VARCHAR(255),
    IN p_field VARCHAR(500),
    IN p_jname VARCHAR(500),
    IN p_pages INT,
    IN p_fig INT
)
BEGIN
    UPDATE materials 
    SET material_type_id = p_type_id, 
        heading = p_heading, 
        link = p_link,
        date_receipt = p_date_receipt, 
        date_official = p_date_official,
        additional_authors = p_additional_authors,
        field = p_field,
        jname = p_jname,
        pages = p_pages,
        fig = p_fig
    WHERE material_id = p_material_id;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `update_material_type`(
    IN p_material_type_id INT,
    IN p_type_name VARCHAR(45)
)
BEGIN
    UPDATE material_types 
    SET type_name = COALESCE(p_type_name, type_name)
    WHERE material_type_id = p_material_type_id;
    
    SELECT CONCAT('Тип материала обновлен. Затронуто строк: ', ROW_COUNT()) AS result;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `update_natural_person`(
    IN p_person_id INT,
    IN p_name VARCHAR(45),
    IN p_surname VARCHAR(45),
    IN p_patronymic VARCHAR(45),
    IN p_login VARCHAR(45),
    IN p_password VARCHAR(255)
)
BEGIN
    UPDATE natural_person 
    SET 
        name = COALESCE(p_name, name),
        surname = COALESCE(p_surname, surname),
        patronymic = COALESCE(p_patronymic, patronymic),
        login = COALESCE(p_login, login),
        password = COALESCE(p_password, password)
    WHERE natperson_id = p_person_id;
    
    SELECT CONCAT('Данные обновлены. Затронуто строк: ', ROW_COUNT()) AS result;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `update_post`(
    IN p_post_id INT,
    IN p_post_name VARCHAR(45),
    IN p_division VARCHAR(45),
    IN p_date_start DATE,
    IN p_date_end DATE
)
BEGIN
    UPDATE post 
    SET 
        post_name = COALESCE(p_post_name, post_name),
        division = COALESCE(p_division, division),
        date_start = COALESCE(p_date_start, date_start),
        date_end = COALESCE(p_date_end, date_end)
    WHERE post_id = p_post_id;
    
    SELECT CONCAT('Должность обновлена. Затронуто строк: ', ROW_COUNT()) AS result;
END ;;
DELIMITER ;

SET collation_connection = utf8mb4_0900_ai_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `update_vkek_check`(
    IN p_check_id INT,
    IN p_material_id INT,
    IN p_date_start DATE,
    IN p_date_end DATE,
    IN p_result CHAR(1)
)
BEGIN
    UPDATE vkek_check 
    SET material_id = p_material_id, 
        date_start = p_date_start, 
        date_end = p_date_end, 
        result = p_result
    WHERE vkek_check_id = p_check_id;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `update_vkek_commission`(
    IN p_commission_id INT,
    IN p_material_id INT,
    IN p_vkek_check_id INT,
    IN p_vkek_group_id INT,
    IN p_act_number INT,
    IN p_protocol_number INT,
    IN p_date DATE
)
BEGIN
    UPDATE vkek_commission 
    SET 
        material_id = COALESCE(p_material_id, material_id),
        vkek_check_id = COALESCE(p_vkek_check_id, vkek_check_id),
        vkek_id = COALESCE(p_vkek_group_id, vkek_id),
        act_number = COALESCE(p_act_number, act_number),
        protocol_number = COALESCE(p_protocol_number, protocol_number),
        date = COALESCE(p_date, date)
    WHERE vkek_commission_id = p_commission_id;
    
    SELECT CONCAT('Комиссия ВКЭК обновлена. Затронуто строк: ', ROW_COUNT()) AS result;
END ;;
DELIMITER ;

SET collation_connection = cp866_general_ci;
SET sql_mode = 'ONLY_FULL_GROUP_BY,STRICT_TRANS_TABLES,NO_ZERO_IN_DATE,NO_ZERO_DATE,ERROR_FOR_DIVISION_BY_ZERO,NO_ENGINE_SUBSTITUTION';
DELIMITER ;;
CREATE PROCEDURE `update_vkek_role`(
    IN p_role_id INT,
    IN p_role_type_id INT,
    IN p_vkek_group_id INT,
    IN p_date_start DATE,
    IN p_date_end DATE
)
BEGIN
    UPDATE vkek_role 
    SET 
        vkek_role_type_id = COALESCE(p_role_type_id, vkek_role_type_id),
        vkek_id = COALESCE(p_vkek_group_id, vkek_id),
        date_start = COALESCE(p_date_start, date_start),
        date_end = COALESCE(p_date_end, date_end)
    WHERE vkek_role_id = p_role_id;
    
    SELECT CONCAT('Роль ВКЭК обновлена. Затронуто строк: ', ROW_COUNT()) AS result;
END ;;
DELIMITER ;

SET FOREIGN_KEY_CHECKS = @nir4_saved_fk;
SET sql_mode = @nir4_saved_sql_mode;
SET collation_connection = @nir4_saved_collation;
