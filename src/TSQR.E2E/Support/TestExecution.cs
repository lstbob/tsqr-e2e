// Autheo answers a second sign-in of the same user that overlaps the first with 409 (optimistic concurrency on LastLoginAt).
[assembly: CollectionBehavior(DisableTestParallelization = true)]
