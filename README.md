## Explanation of the branches
master
> .NET 9 libraries   
> Working with `jsonb`  

dotnet-10-v1
> .NET 10 libraries  
> `dotnet ef migration add Init`  
> Error is thrown `The exception 'The type 'ImmutableHashSet<string>' cannot be used as a primitive collection because it is not an array and does not implement 'IList<string>'.`

dotnet-10-v2
> Change the `ImmutableHashSet<string>` to `List<string>`  
> Migration generates successfully  
> Run app to insert car in the db  
> Error is thrown `No parameterless constructor defined for type 'System.Collections.Immutable.ImmutableList1'[System.String]'.`  

dotnet-10-v3
> Removed attribute and declared `jsonb` columns in DbContext  
> Run app to insert car in the db  
> Successfully added but only saved `capacity` property of the list  
> When retrieving cars all properties are empty  
