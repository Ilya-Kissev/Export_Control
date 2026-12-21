-- Additive migration; run only after 001_application_accounts.sql.
CREATE TABLE IF NOT EXISTS app_record_versions (
    entity VARCHAR(32) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    record_id INT NOT NULL,
    revision BIGINT NOT NULL DEFAULT 0,
    PRIMARY KEY (entity, record_id)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS app_audit_log (
    audit_id BIGINT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    user_id BIGINT NOT NULL,
    operation VARCHAR(160) NOT NULL,
    created_at DATETIME(6) NOT NULL DEFAULT (UTC_TIMESTAMP(6))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT IGNORE INTO app_permissions(permission_code,description) VALUES
    ('materials.edit','Добавление и изменение материалов'),
    ('materials.delete','Удаление материалов'),
    ('ec.view','Просмотр проверок и комиссий ЭК'),
    ('ec.edit','Добавление и изменение проверок и комиссий ЭК'),
    ('ec.delete','Удаление проверок и комиссий ЭК'),
    ('vkek.view','Просмотр проверок и комиссий ВКЭК'),
    ('vkek.edit','Добавление и изменение проверок и комиссий ВКЭК'),
    ('vkek.delete','Удаление проверок и комиссий ВКЭК'),
    ('directories.view','Просмотр справочников'),
    ('directories.edit','Изменение справочников'),
    ('documents.generate','Создание документов');

-- Bootstrap the initial administrator, once. Further rights are stored in DB.
-- The marker prevents a repeated setup from overriding manually revoked rights.
INSERT IGNORE INTO app_record_versions(entity,record_id,revision) VALUES('bootstrap-permissions',0,0);
INSERT IGNORE INTO app_user_permissions(user_id,permission_code)
SELECT u.user_id,p.permission_code FROM app_users u CROSS JOIN app_permissions p
WHERE u.normalized_login='ADMIN'
  AND (SELECT revision FROM app_record_versions WHERE entity='bootstrap-permissions' AND record_id=0)=0;
UPDATE app_record_versions SET revision=1 WHERE entity='bootstrap-permissions' AND record_id=0;
