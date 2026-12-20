-- SQLITE DB Initialization

-- Users and Groups

CREATE TABLE IF NOT EXISTS 'groups' (
    'id' STRING PRIMARY KEY,
    'nickname' STRING
) STRICT;

CREATE TABLE IF NOT EXISTS 'users' (
    'id' STRING PRIMARY KEY,
    'group_id' STRING NOT NULL,
    FOREIGN KEY ('group_id') REFERENCES 'groups' ('id')
) STRICT;

-- Quest and Task Progress

CREATE TABLE IF NOT EXISTS 'task_progress' (
    'group_id' STRING NOT NULL,
    'quest_id' STRING NOT NULL,
    'index' INTEGER NOT NULL,
    'completed' BOOLEAN NOT NULL,
    'data' BLOB,
    PRIMARY KEY ('group_id', 'quest_id', 'index'),
    FOREIGN KEY ('group_id') REFERENCES 'groups' ('id')
) STRICT;
