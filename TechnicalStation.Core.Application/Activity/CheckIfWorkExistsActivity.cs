using Common.Application.Contract.Service;
using System;
using System.Data;
using System.Threading.Tasks;
using TechnicalStation.Core.DAL.Contract;
using TechnicalStation.Core.Domain.Work;

namespace TechnicalStation.Core.Application.Activity
{
    public class CheckIfWorkExistsActivity : ICheckIfExistsActivity<Work>
    {
        private IWorkRepository workRepository;

        public CheckIfWorkExistsActivity(IWorkRepository workRepository)
        {
            this.workRepository = workRepository;
        }

        public async Task<Work> Execute(int id, bool throwIfDoesNotExist = true)
        {
            Work existedEntity = await this.workRepository.GetByIdAsync(id);

            if (existedEntity == null && throwIfDoesNotExist)
            {
                string message = $"Work with Id: {id} does not exist.";

                throw new DataException(message);
            }

            return existedEntity;
        }

        public async Task<Work> Execute(Work work, bool throwIfExists = true)
        {
            try
            {
                Work existedEntity = await this.workRepository.GetByDescriptionAndOrderId(work.OrderId, work.Description);

                if (existedEntity != null && throwIfExists)
                {
                    string message = $"Work with the same OrderId: {existedEntity.OrderId} and Description: {existedEntity.Description} already exists. [Id] = {existedEntity.Id}";

                    throw new DataException(message);
                }

                return existedEntity;
            }
            catch (Exception ex)
            {
                if (ex is MissingMemberException && !throwIfExists)
                {
                    throw ex;
                }
                else
                {
                    throw ex;
                }

            }
        }
    }
}
