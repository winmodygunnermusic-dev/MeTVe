# SQL Server setup and persistence

1. Create an empty SQL Server database named `MeTVe` (SQL Server 2012+ recommended).
2. Execute `Database/001_InitialSchema.sql` using SSMS or sqlcmd.
3. Configure the `MeTVe` connection string in `Web.config` on the server. Prefer Windows authentication where available; never commit credentials.
4. Grant the IIS application identity the required DML permissions on `dbo.PlatformStateStore` and `dbo.Channels`, plus REFERENCES/EXECUTE access for `dbo.ChannelIdList`.
5. Recycle the application pool and request `Api/PlatformApi.ashx?action=dashboard`.

## Persistence behavior

The current alpha domain model is one `PlatformState` object graph. SQL mode stores that graph in `dbo.PlatformStateStore` and mirrors channel identity and channel properties into the normalized `dbo.Channels` table. Read-modify-write uses a serializable SQL transaction and row/range locks, and the channel mirror is updated in the same transaction. Unique constraints on channel name and slug provide database-level duplicate protection.

The other normalized tables in the schema are migration foundations for future media, scheduling, playout, identity, interactivity, EPG and monetization services. They are not yet wired to those domain services; their existence does not mean those modules are production complete.

If the connection string is blank, MeTVe deliberately uses `App_Data/platform-state.json` for backwards-compatible demo mode. This is a single-process fallback. Writes use a temporary file and replacement to reduce corruption risk.

## Backup and restore

Use SQL Server full/differential/log backups appropriate to the recovery objective, and test restores to a separate database before production changes. In JSON demo mode, stop the IIS application pool and back up `App_Data/platform-state.json` and any `.bak` file.
