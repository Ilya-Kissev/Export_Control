-- Apply to the selected application database using the local setup tool.
-- Existing business tables and their records are preserved.
CREATE TABLE IF NOT EXISTS app_users (
    user_id BIGINT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    natperson_id INT NULL,
    login VARCHAR(64) NOT NULL,
    normalized_login VARCHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    display_name VARCHAR(200) NOT NULL,
    password_hash VARCHAR(512) NOT NULL,
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_at DATETIME(6) NOT NULL DEFAULT (UTC_TIMESTAMP(6)),
    UNIQUE KEY uk_app_users_login (normalized_login),
    CONSTRAINT fk_app_user_person FOREIGN KEY (natperson_id)
        REFERENCES natural_person(natperson_id) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS app_permissions (
    permission_code VARCHAR(64) CHARACTER SET ascii COLLATE ascii_bin PRIMARY KEY,
    description VARCHAR(200) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS app_user_permissions (
    user_id BIGINT NOT NULL,
    permission_code VARCHAR(64) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    PRIMARY KEY (user_id, permission_code),
    CONSTRAINT fk_app_permission_user FOREIGN KEY (user_id)
        REFERENCES app_users(user_id) ON DELETE CASCADE,
    CONSTRAINT fk_app_permission_code FOREIGN KEY (permission_code)
        REFERENCES app_permissions(permission_code) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS app_sessions (
    token_hash BINARY(32) NOT NULL PRIMARY KEY,
    user_id BIGINT NOT NULL,
    expires_at DATETIME(6) NOT NULL,
    created_at DATETIME(6) NOT NULL DEFAULT (UTC_TIMESTAMP(6)),
    KEY ix_app_session_expiry (expires_at),
    CONSTRAINT fk_app_session_user FOREIGN KEY (user_id)
        REFERENCES app_users(user_id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT IGNORE INTO app_permissions (permission_code, description) VALUES
    ('materials.view', 'Просмотр материалов'),
    ('users.manage', 'Управление пользователями');
