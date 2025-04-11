SELECT * 
FROM dbo.TrackResources jr
INNER JOIN dbo.Tracks j ON jr.TrackId = j.TrackId;
