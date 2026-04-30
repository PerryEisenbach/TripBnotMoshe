CREATE DATABASE [TripBmotMoshe]
 GO
CREATE TABLE [dbo].[Users](
	[UserID] [nvarchar](9) NOT NULL PRIMARY KEY,
	[FirstName] [nvarchar](50) NOT NULL,
	[LastName] [nvarchar](50) NOT NULL,
	[ClassNumber] [int] NOT NULL,
	[UserType] [nvarchar](7) NOT NULL,
)
GO
