/* Hpu2HocVuSo — schema khớp model .NET hiện tại.
   SSMS: chọn instance → New Query → chạy cả file.
   Không insert tài khoản mẫu ở đây; mật khẩu phải được hash bằng ASP.NET Identity.

   Nếu dbo.Courses đã tồn tại, câu ALTER tương ứng là:
   ALTER TABLE dbo.Courses WITH CHECK ADD CONSTRAINT CK_Courses_Status
       CHECK (Status IN (N'Draft', N'Pending', N'Published'));
*/
IF DB_ID(N'Hpu2HocVuSo') IS NULL
    CREATE DATABASE Hpu2HocVuSo;
GO
USE Hpu2HocVuSo;
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
CREATE TABLE dbo.Users (
    Id              UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    Email           NVARCHAR(190)    NOT NULL,
    PasswordHash    NVARCHAR(500)    NOT NULL,
    DisplayName     NVARCHAR(150)    NOT NULL,
    UnitName        NVARCHAR(190)    NULL,
    Role            NVARCHAR(30)     NOT NULL CONSTRAINT DF_Users_Role DEFAULT N'Student',
    Status          NVARCHAR(20)     NOT NULL CONSTRAINT DF_Users_Status DEFAULT N'Active',
    CreatedAt       DATETIME2        NOT NULL CONSTRAINT DF_Users_Created DEFAULT SYSUTCDATETIME(),
    LastLoginAt     DATETIME2        NULL
);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Users_Email')
    CREATE UNIQUE INDEX IX_Users_Email ON dbo.Users(Email);

IF OBJECT_ID(N'dbo.Courses', N'U') IS NULL
CREATE TABLE dbo.Courses (
    Id               UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    Code             NVARCHAR(50)     NOT NULL,
    Slug             NVARCHAR(190)    NOT NULL,
    Title            NVARCHAR(255)    NOT NULL,
    Summary          NVARCHAR(MAX)    NULL,
    Outcomes         NVARCHAR(MAX)    NULL,
    DurationMinutes  INT              NOT NULL CONSTRAINT DF_Courses_Dur DEFAULT 0,
    Level            NVARCHAR(80)     NOT NULL CONSTRAINT DF_Courses_Level DEFAULT N'Cơ bản',
    Audience         NVARCHAR(80)     NOT NULL CONSTRAINT DF_Courses_Aud DEFAULT N'all',
    Category         NVARCHAR(80)     NOT NULL CONSTRAINT DF_Courses_Cat DEFAULT N'skills',
    Tone             NVARCHAR(30)     NOT NULL CONSTRAINT DF_Courses_Tone DEFAULT N'red',
    Label            NVARCHAR(100)    NULL,
    Status           NVARCHAR(20)     NOT NULL CONSTRAINT DF_Courses_Status DEFAULT N'Draft',
    SortOrder        INT              NOT NULL CONSTRAINT DF_Courses_Sort DEFAULT 0,
    LecturerId       UNIQUEIDENTIFIER NULL,
    CreatedAt        DATETIME2        NOT NULL CONSTRAINT DF_Courses_Created DEFAULT SYSUTCDATETIME(),
    UpdatedAt        DATETIME2        NULL,
    CONSTRAINT FK_Courses_Lecturer FOREIGN KEY (LecturerId) REFERENCES dbo.Users(Id) ON DELETE SET NULL
);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Courses_Code')
    CREATE UNIQUE INDEX IX_Courses_Code ON dbo.Courses(Code);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Courses_Slug')
    CREATE UNIQUE INDEX IX_Courses_Slug ON dbo.Courses(Slug);
IF NOT EXISTS (
    SELECT 1
    FROM sys.check_constraints
    WHERE name = N'CK_Courses_Status'
      AND parent_object_id = OBJECT_ID(N'dbo.Courses')
)
    ALTER TABLE dbo.Courses WITH CHECK
        ADD CONSTRAINT CK_Courses_Status CHECK (Status IN (N'Draft', N'Pending', N'Published'));

IF OBJECT_ID(N'dbo.Lessons', N'U') IS NULL
CREATE TABLE dbo.Lessons (
    Id                     UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    CourseId               UNIQUEIDENTIFIER NOT NULL,
    Title                  NVARCHAR(255)    NOT NULL,
    Objective              NVARCHAR(MAX)    NULL,
    Content                NVARCHAR(MAX)    NULL,
    Scenario               NVARCHAR(MAX)    NULL,
    Practice               NVARCHAR(MAX)    NULL,
    VideoPath              NVARCHAR(500)    NULL,
    VideoUrl               NVARCHAR(500)    NULL,
    VideoRequiredPercent   INT              NOT NULL CONSTRAINT DF_Lessons_Pct DEFAULT 80,
    SourceNote             NVARCHAR(MAX)    NULL,
    ReviewedAt             DATETIME2        NULL,
    DurationMinutes        INT              NOT NULL CONSTRAINT DF_Lessons_Dur DEFAULT 5,
    SortOrder              INT              NOT NULL CONSTRAINT DF_Lessons_Sort DEFAULT 0,
    Status                 NVARCHAR(20)     NOT NULL CONSTRAINT DF_Lessons_Status DEFAULT N'Published',
    CreatedAt              DATETIME2        NOT NULL CONSTRAINT DF_Lessons_Created DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Lessons_Course FOREIGN KEY (CourseId) REFERENCES dbo.Courses(Id) ON DELETE CASCADE
);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Lessons_Course')
    CREATE INDEX IX_Lessons_Course ON dbo.Lessons(CourseId, SortOrder);

IF OBJECT_ID(N'dbo.LearningPaths', N'U') IS NULL
CREATE TABLE dbo.LearningPaths (
    Id          UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    Slug        NVARCHAR(190)    NOT NULL,
    Title       NVARCHAR(255)    NOT NULL,
    Audience    NVARCHAR(190)    NOT NULL,
    Level       NVARCHAR(100)    NOT NULL,
    Summary     NVARCHAR(MAX)    NULL,
    LegalBasis  NVARCHAR(MAX)    NULL,
    Status      NVARCHAR(20)     NOT NULL CONSTRAINT DF_Paths_Status DEFAULT N'Published',
    SortOrder   INT              NOT NULL CONSTRAINT DF_Paths_Sort DEFAULT 0,
    CreatedAt   DATETIME2        NOT NULL CONSTRAINT DF_Paths_Created DEFAULT SYSUTCDATETIME()
);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Paths_Slug')
    CREATE UNIQUE INDEX IX_Paths_Slug ON dbo.LearningPaths(Slug);

IF OBJECT_ID(N'dbo.LearningPathCourses', N'U') IS NULL
CREATE TABLE dbo.LearningPathCourses (
    PathId    UNIQUEIDENTIFIER NOT NULL,
    CourseId  UNIQUEIDENTIFIER NOT NULL,
    SortOrder INT              NOT NULL CONSTRAINT DF_LPC_Sort DEFAULT 0,
    CONSTRAINT PK_LearningPathCourses PRIMARY KEY (PathId, CourseId),
    CONSTRAINT FK_LPC_Path FOREIGN KEY (PathId) REFERENCES dbo.LearningPaths(Id) ON DELETE CASCADE,
    CONSTRAINT FK_LPC_Course FOREIGN KEY (CourseId) REFERENCES dbo.Courses(Id) ON DELETE CASCADE
);

IF OBJECT_ID(N'dbo.CompetencyDomains', N'U') IS NULL
CREATE TABLE dbo.CompetencyDomains (
    Id          UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    DomainCode  NVARCHAR(10)     NOT NULL,
    Title       NVARCHAR(255)    NOT NULL,
    Description NVARCHAR(MAX)    NULL
);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Domains_Code')
    CREATE UNIQUE INDEX IX_Domains_Code ON dbo.CompetencyDomains(DomainCode);

IF OBJECT_ID(N'dbo.CourseCompetencies', N'U') IS NULL
CREATE TABLE dbo.CourseCompetencies (
    CourseId UNIQUEIDENTIFIER NOT NULL,
    DomainId UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT PK_CourseCompetencies PRIMARY KEY (CourseId, DomainId),
    CONSTRAINT FK_CC_Course FOREIGN KEY (CourseId) REFERENCES dbo.Courses(Id) ON DELETE CASCADE,
    CONSTRAINT FK_CC_Domain FOREIGN KEY (DomainId) REFERENCES dbo.CompetencyDomains(Id) ON DELETE CASCADE
);

IF OBJECT_ID(N'dbo.QuizQuestions', N'U') IS NULL
CREATE TABLE dbo.QuizQuestions (
    Id          UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    LessonId    UNIQUEIDENTIFIER NOT NULL,
    Question    NVARCHAR(MAX)    NOT NULL,
    Explanation NVARCHAR(MAX)    NULL,
    SortOrder   INT              NOT NULL CONSTRAINT DF_Quiz_Sort DEFAULT 0,
    CONSTRAINT FK_Quiz_Lesson FOREIGN KEY (LessonId) REFERENCES dbo.Lessons(Id) ON DELETE CASCADE
);

IF OBJECT_ID(N'dbo.QuizOptions', N'U') IS NULL
CREATE TABLE dbo.QuizOptions (
    Id         UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    QuizId     UNIQUEIDENTIFIER NOT NULL,
    OptionText NVARCHAR(MAX)    NOT NULL,
    IsCorrect  BIT              NOT NULL CONSTRAINT DF_Opt_Correct DEFAULT 0,
    SortOrder  INT              NOT NULL CONSTRAINT DF_Opt_Sort DEFAULT 0,
    CONSTRAINT FK_Opt_Quiz FOREIGN KEY (QuizId) REFERENCES dbo.QuizQuestions(Id) ON DELETE CASCADE
);

IF OBJECT_ID(N'dbo.LessonProgresses', N'U') IS NULL
CREATE TABLE dbo.LessonProgresses (
    Id          UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    UserId      UNIQUEIDENTIFIER NOT NULL,
    LessonId    UNIQUEIDENTIFIER NOT NULL,
    Status      NVARCHAR(20)     NOT NULL CONSTRAINT DF_Prog_Status DEFAULT N'Started',
    BestScore   DECIMAL(5,2)     NOT NULL CONSTRAINT DF_Prog_Score DEFAULT 0,
    Attempts    INT              NOT NULL CONSTRAINT DF_Prog_Att DEFAULT 0,
    StartedAt   DATETIME2        NOT NULL CONSTRAINT DF_Prog_Start DEFAULT SYSUTCDATETIME(),
    CompletedAt DATETIME2        NULL,
    UpdatedAt   DATETIME2        NOT NULL CONSTRAINT DF_Prog_Upd DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Prog_User FOREIGN KEY (UserId) REFERENCES dbo.Users(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Prog_Lesson FOREIGN KEY (LessonId) REFERENCES dbo.Lessons(Id) ON DELETE CASCADE
);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Prog_UserLesson')
    CREATE UNIQUE INDEX IX_Prog_UserLesson ON dbo.LessonProgresses(UserId, LessonId);

IF OBJECT_ID(N'dbo.QuizAttempts', N'U') IS NULL
CREATE TABLE dbo.QuizAttempts (
    Id          UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    UserId      UNIQUEIDENTIFIER NOT NULL,
    LessonId    UNIQUEIDENTIFIER NOT NULL,
    Score       DECIMAL(5,2)     NOT NULL,
    AnswersJson NVARCHAR(MAX)    NULL,
    CreatedAt   DATETIME2        NOT NULL CONSTRAINT DF_Att_Created DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Att_User FOREIGN KEY (UserId) REFERENCES dbo.Users(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Att_Lesson FOREIGN KEY (LessonId) REFERENCES dbo.Lessons(Id) ON DELETE NO ACTION
);

IF OBJECT_ID(N'dbo.VideoProgresses', N'U') IS NULL
CREATE TABLE dbo.VideoProgresses (
    UserId          UNIQUEIDENTIFIER NOT NULL,
    LessonId        UNIQUEIDENTIFIER NOT NULL,
    WatchedPercent  INT              NOT NULL CONSTRAINT DF_Vid_Pct DEFAULT 0,
    UpdatedAt       DATETIME2        NOT NULL CONSTRAINT DF_Vid_Upd DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_VideoProgresses PRIMARY KEY (UserId, LessonId),
    CONSTRAINT FK_Vid_User FOREIGN KEY (UserId) REFERENCES dbo.Users(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Vid_Lesson FOREIGN KEY (LessonId) REFERENCES dbo.Lessons(Id) ON DELETE NO ACTION
);

IF OBJECT_ID(N'dbo.CourseSources', N'U') IS NULL
CREATE TABLE dbo.CourseSources (
    Id         UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    CourseId   UNIQUEIDENTIFIER NOT NULL,
    Title      NVARCHAR(255)    NOT NULL,
    SourceUrl  NVARCHAR(700)    NOT NULL,
    ReviewedAt DATETIME2        NULL,
    CONSTRAINT FK_Src_Course FOREIGN KEY (CourseId) REFERENCES dbo.Courses(Id) ON DELETE CASCADE
);

IF OBJECT_ID(N'dbo.AppSettings', N'U') IS NULL
CREATE TABLE dbo.AppSettings (
    [Key]     NVARCHAR(100) NOT NULL PRIMARY KEY,
    Value     NVARCHAR(MAX) NULL,
    UpdatedAt DATETIME2     NOT NULL CONSTRAINT DF_Set_Upd DEFAULT SYSUTCDATETIME()
);

IF OBJECT_ID(N'dbo.AuditLogs', N'U') IS NULL
CREATE TABLE dbo.AuditLogs (
    Id         UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    UserId     UNIQUEIDENTIFIER NULL,
    Action     NVARCHAR(100)    NOT NULL,
    ObjectType NVARCHAR(80)     NULL,
    ObjectId   UNIQUEIDENTIFIER NULL,
    Details    NVARCHAR(MAX)    NULL,
    CreatedAt  DATETIME2        NOT NULL CONSTRAINT DF_Audit_Created DEFAULT SYSUTCDATETIME()
);
GO
