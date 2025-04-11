-- Bulk Update SQL Query with Company Names
UPDATE JobResources
SET Company = CASE
    -- .NET Developer Resources (1-10)
    WHEN JobResourceId = 1 THEN 'Tech Solutions Inc.' -- LinkedIn
    WHEN JobResourceId = 2 THEN 'DevCorp' -- Indeed
    WHEN JobResourceId = 3 THEN 'Glassdoor Featured Employer' -- Glassdoor
    WHEN JobResourceId = 4 THEN 'RemoteTech' -- RemoteOK
    WHEN JobResourceId = 5 THEN 'Turing.com' -- Turing
    WHEN JobResourceId = 6 THEN 'Startup Ventures' -- AngelList
    WHEN JobResourceId = 7 THEN 'InnovateTech' -- Wellfound
    WHEN JobResourceId = 8 THEN 'CareerBuilder Network' -- CareerBuilder
    WHEN JobResourceId = 9 THEN 'FlexWork International' -- FlexJobs
    WHEN JobResourceId = 10 THEN 'ZipRecruiter Partner' -- ZipRecruiter
    
    -- Flutter Developer Resources (11-20)
    WHEN JobResourceId = 11 THEN 'Mobile Solutions Ltd.' -- LinkedIn
    WHEN JobResourceId = 12 THEN 'AppDev Corp' -- Indeed
    WHEN JobResourceId = 13 THEN 'Flutter Experts' -- Glassdoor
    WHEN JobResourceId = 14 THEN 'RemoteMobile' -- RemoteOK
    WHEN JobResourceId = 15 THEN 'Turing Mobile' -- Turing
    WHEN JobResourceId = 16 THEN 'Flutter Startups' -- AngelList
    WHEN JobResourceId = 17 THEN 'AppInnovate' -- Wellfound
    WHEN JobResourceId = 18 THEN 'Mobile Careers' -- CareerBuilder
    WHEN JobResourceId = 19 THEN 'FlexFlutter' -- FlexJobs
    WHEN JobResourceId = 20 THEN 'ZipRecruiter Mobile' -- ZipRecruiter
    
    -- UI/UX Designer Resources (21-30)
    WHEN JobResourceId = 21 THEN 'DesignHub' -- LinkedIn
    WHEN JobResourceId = 22 THEN 'Creative Solutions' -- Indeed
    WHEN JobResourceId = 23 THEN 'UI Masters' -- Glassdoor
    WHEN JobResourceId = 24 THEN 'RemoteDesign' -- RemoteOK
    WHEN JobResourceId = 25 THEN 'Turing Design' -- Turing
    WHEN JobResourceId = 26 THEN 'Design Startups' -- AngelList
    WHEN JobResourceId = 27 THEN 'DesignInnovate' -- Wellfound
    WHEN JobResourceId = 28 THEN 'Creative Careers' -- CareerBuilder
    WHEN JobResourceId = 29 THEN 'FlexDesign' -- FlexJobs
    WHEN JobResourceId = 30 THEN 'ZipRecruiter Creative' -- ZipRecruiter
    
    -- Arabic Resources (31-60) - Same companies but with Arabic names
    WHEN JobResourceId = 31 THEN 'Tech Solutions Inc.' -- LinkedIn
    WHEN JobResourceId = 32 THEN 'DevCorp' -- Indeed
    WHEN JobResourceId = 33 THEN 'Glassdoor Featured Employer' -- Glassdoor
    WHEN JobResourceId = 34 THEN 'RemoteTech' -- RemoteOK
    WHEN JobResourceId = 35 THEN 'Turing.com' -- Turing
    WHEN JobResourceId = 36 THEN 'Startup Ventures' -- AngelList
    WHEN JobResourceId = 37 THEN 'InnovateTech' -- Wellfound
    WHEN JobResourceId = 38 THEN 'CareerBuilder Network' -- CareerBuilder
    WHEN JobResourceId = 39 THEN 'FlexWork International' -- FlexJobs
    WHEN JobResourceId = 40 THEN 'ZipRecruiter Partner' -- ZipRecruiter
    WHEN JobResourceId = 41 THEN 'Mobile Solutions Ltd.' -- LinkedIn
    WHEN JobResourceId = 42 THEN 'AppDev Corp' -- Indeed
    WHEN JobResourceId = 43 THEN 'Flutter Experts' -- Glassdoor
    WHEN JobResourceId = 44 THEN 'RemoteMobile' -- RemoteOK
    WHEN JobResourceId = 45 THEN 'Turing Mobile' -- Turing
    WHEN JobResourceId = 46 THEN 'Flutter Startups' -- AngelList
    WHEN JobResourceId = 47 THEN 'AppInnovate' -- Wellfound
    WHEN JobResourceId = 48 THEN 'Mobile Careers' -- CareerBuilder
    WHEN JobResourceId = 49 THEN 'FlexFlutter' -- FlexJobs
    WHEN JobResourceId = 50 THEN 'ZipRecruiter Mobile' -- ZipRecruiter
    WHEN JobResourceId = 51 THEN 'DesignHub' -- LinkedIn
    WHEN JobResourceId = 52 THEN 'Creative Solutions' -- Indeed
    WHEN JobResourceId = 53 THEN 'UI Masters' -- Glassdoor
    WHEN JobResourceId = 54 THEN 'RemoteDesign' -- RemoteOK
    WHEN JobResourceId = 55 THEN 'Turing Design' -- Turing
    WHEN JobResourceId = 56 THEN 'Design Startups' -- AngelList
    WHEN JobResourceId = 57 THEN 'DesignInnovate' -- Wellfound
    WHEN JobResourceId = 58 THEN 'Creative Careers' -- CareerBuilder
    WHEN JobResourceId = 59 THEN 'FlexDesign' -- FlexJobs
    WHEN JobResourceId = 60 THEN 'ZipRecruiter Creative' -- ZipRecruiter
END
WHERE JobResourceId BETWEEN 1 AND 60;