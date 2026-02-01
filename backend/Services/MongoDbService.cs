using backend.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace backend.Services;

public class MongoDbService
{
    private readonly IMongoCollection<ProgramEntity> _programsCollection;

    public MongoDbService(IConfiguration config)
    {
        var connectionString = config.GetConnectionString("MongoDb");
        var databaseName = config["ConnectionStrings:DatabaseName"];
        var mongoClient = new MongoClient(connectionString);
        var mongoDatabase = mongoClient.GetDatabase(databaseName);

        _programsCollection = mongoDatabase.GetCollection<ProgramEntity>("Programs");
    }

    public async Task<List<ProgramEntity>> GetAsync() =>
        await _programsCollection.Find(_ => true).ToListAsync();

    public async Task<ProgramEntity?> GetAsync(string id) =>
        await _programsCollection.Find(x => x.Id == id).FirstOrDefaultAsync();

    public async Task CreateAsync(ProgramEntity newProgram) =>
        await _programsCollection.InsertOneAsync(newProgram);

    public async Task UpdateAsync(string id, ProgramEntity updatedProgram) =>
        await _programsCollection.ReplaceOneAsync(x => x.Id == id, updatedProgram);

    public async Task RemoveAsync(string id) =>
        await _programsCollection.DeleteOneAsync(x => x.Id == id);
}
