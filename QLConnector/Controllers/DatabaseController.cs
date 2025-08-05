using Microsoft.AspNetCore.Mvc;
using QLConnector.Models;
using QLConnector.Service;
using System.Diagnostics;

using System.Data;

namespace QLConnector.Controllers
{

    [Route("[controller]/[action]")]

    public class DatabaseController : Controller
    {
        private readonly ConnectorService _service;

       private readonly QueryStorageService _queryStorage;

        public DatabaseController(ConnectorService service ,QueryStorageService queryStorage)
        {
            _service = service;
            _queryStorage = queryStorage;
        }


        public IActionResult Index()
        {
            return View();
        }

        [HttpPost("/Database/tables")]
        public async Task<IActionResult> GetTables([FromBody] ConnectionInput input)
        {
            try
            {
                var connector = _service.GetConnector(input.DbType);
                var tables = await connector.GetTableNamesAsync(input.ConnectionString);
                return Ok(tables);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message }); // Return as JSON
            }
        }

        [HttpPost("/Database/data")]
        public async Task<IActionResult> GetTableData([FromBody] QueryInput input)
        {
            try
            {
                var connector = _service.GetConnector(input.DbType);
                var data = await connector.GetTableDataAsync(input.ConnectionString, input.TableName);

                // Convert DataTable to JSON-serializable object
                var result = new List<Dictionary<string, object>>();
                foreach (DataRow row in data.Rows)
                {
                    var rowDict = new Dictionary<string, object>();
                    foreach (DataColumn col in data.Columns)
                    {
                        rowDict[col.ColumnName] = row[col];
                    }
                    result.Add(rowDict);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message }); // Return as JSON
            }
        }


        [HttpPost("/Database/custom-query")]
        public async Task<IActionResult> RunCustomQuery([FromBody] CustomQueryInput input)
        {
            try
            {
                var connector = _service.GetConnector(input.DbType);
                var result = await connector.RunCustomQueryAsync(input.ConnectionString, input.Tables, input.Columns, input.WhereClause);
                var savedQuery = new SavedQueryModel
                {
                    ConnectionString = input.ConnectionString,
                    SqlQuery = $"SELECT {input.Columns} FROM {input.Tables}" +
                       (!string.IsNullOrEmpty(input.WhereClause) ? $" WHERE {input.WhereClause}" : ""),
                    SqlType = input.DbType,
                    WhereClause = input.WhereClause
                };

                await _queryStorage.SaveQueryAsync(savedQuery);


                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }


        [HttpPost("/Database/save-query")]
        public async Task<IActionResult> SaveQuery([FromBody] SavedQueryModel input)
        {
            try
            {
                await _queryStorage.SaveQueryAsync(input);
                return Ok(new { message = "Query saved successfully!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("/Database/saved-queries")]
        public async Task<IActionResult> GetAllSavedQueries()
        {
            try
            {
                var queries = await _queryStorage.GetAllQueriesAsync();
                return View("SavedQueriesView", queries);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }


        [HttpGet("/Database/QueryDetail/{id}")]
        public async Task<IActionResult> QueryDetail(int id)
        {
            try
            {
                var query = await _queryStorage.GetQueryByIdAsync(id);
                if (query == null)
                    return NotFound("Query not found");

                return View("QueryDetail", query);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }


    }


}


