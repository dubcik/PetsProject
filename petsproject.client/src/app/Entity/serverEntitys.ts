export interface AnimalDTO {
    animalId: number;
    name: string;
    animalTypeId: number;
    clientId: number;
  }
  
  export interface AnimalDTOWithAnimalTypeName extends AnimalDTO {
    animalTypename: string;
  }

  export interface AddAnimalDTO {
    name: string;
    animalTypeId: number;
    clientId: number;
  }
  
  export interface AddAnimalTypeDTO {
    description: string;
  }
  
  export interface AnimalTypeDTO {
    animalTypeId: number;
    description: string;
  }
  
  export interface AddBookingDTO {
    bookingDateFrom: Date;
    bookingDateTo: Date;
    userId: number;
    hotelSpaceId: number;
    animalId: number;
  }
  
  export interface BookingDTO {
    bookingId: number;
    bookingDateFrom: Date;
    bookingDateTo: Date;
    userId: number;
    hotelSpaceId: number;
    animalId: number;
  }
  
  export interface BookingDTOWithNames extends BookingDTO {
    userName: string;
    hotelSpaceName: string;
    animalName: string;
  }

  export interface AddClientDTO {
    idnp: string;
    surname: string;
    name: string;
    phoneNumber: string;
    address: string;
    createdDate: Date;
    veterinarName: string;
    veterinarContact: string;
  }
  
  export interface ClientDTO {
    clientId: number;
    idnp: string;
    surname: string;
    name: string;
    phoneNumber: string;
    address: string;
    createdDate: Date;
    veterinarName: string;
    veterinarContact: string;
    animals?: AnimalDTO[];
  }
  
  export interface AddHotelDTO {
    hotelName: string;
    description: string;
  }
  
  export interface HotelDTO {
    hotelId: number;
    hotelName: string;
    description: string;
  }
  
  export interface HotelSpaceDTO {
    hotelSpaceId: number;
    hotelName: string;
    spaceName: string;
    totalCapacity: number;
    occupiedSpaces: number;
    freeSpaces: number;
    animalTypeId: number;
    createdById: number;
    createdDate: Date;
    lastModifiedById: number;
    lastModifiedDate?: Date;
  }

  export interface HotelSpaceDTOWithAnimalTypeName extends HotelSpaceDTO {
    animalTypename: string;
  }
  
  export interface AddHotelSpaceDTO {
    hotelName: string;
    spaceName: string;
    totalCapacity: number;
    animalTypeId: number;
    createdById: number;
    createdDate: Date;
    lastModifiedById: number;
    lastModifiedDate?: Date;
  }
  
  export interface UserDTO {
    userId: number;
    email: string;
    login: string;
    firstName: string;
    lastName: string;
    dateOfBirth: Date;
    isActive: boolean;
    phoneNumber: string;
    roleId: number;
  }
  
  export interface AddUserDTO {
    email: string;
    login: string;
    password: string;
    firstName: string;
    lastName: string;
    dateOfBirth: Date;
    isActive: boolean;
    phoneNumber: string;
    roleId: number;
  }
  