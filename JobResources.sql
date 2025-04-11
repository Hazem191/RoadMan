SELECT * 
FROM dbo.JobResources jr
INNER JOIN dbo.Jobs j ON jr.JobId = j.JobId;
