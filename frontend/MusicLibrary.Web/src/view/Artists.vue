<template>
  <div class="container">
    <header class="page-header">
      <h1>Artists</h1>
    </header>
    <div class="sync_records">
      <div>Artists count: {{ artists.length }}</div>
      <button @click="handleSync" class="btn-sync">Sync artists</button>
    </div>
    <div class="filters">
      <SearchForm @search="handleSearch" />
      <DateForm @start-date-change="handleStartDateChange" @end-date-change="handleEndDateChange" />
      <div class="filter-checks">
        <CheckForm
          @handle-identified="handleIdentified"
          @handle-unidentified="handleUnidentified"
        />
        <DupCheckForm @handle-duplicate="handleDupplicate" />
      </div>
    </div>
    <div class="table-wrap">
      <ArtistsTable
        :artists="artists"
        @handle-sort="handleSort"
        :showActionsCol="true"
        v-if="artists.length > 0"
      />
      <LoadingForm
        v-else
        :isLoading="artistsStore.isLoading"
        :recordName="'artists'"
        :emptyRecordMessage="emptyRecordMessage"
      />
    </div>
  </div>
</template>
<style scoped></style>
<script setup lang="ts">
import { ref, onMounted, computed } from 'vue';
import { useToast } from 'vue-toastification';
import type { Artist } from '@/types/artist';
import { useArtistsStore } from '@/stores/artists';
import {
  filterSearch,
  filterDate,
  filterByIdentificationStatus,
  filterDuplicate,
} from '@/utils/filters';
import { createSortState, orderByField, toggleSort } from '@/utils/sort';
import SearchForm from '@/components/SearchForm.vue';
import DateForm from '@/components/DateForm.vue';
import CheckForm from '@/components/CheckForm.vue';
import DupCheckForm from '@/components/DupCheckForm.vue';
import ArtistsTable from '@/components/layout/ArtistsTable.vue';
import LoadingForm from '@/components/LoadingForm.vue';

const toast = useToast();
const artistsStore = useArtistsStore();

const search = ref<string>('');
const startDate = ref<string>('');
const endDate = ref<string>('');
const identified = ref<boolean>(false);
const unidentified = ref<boolean>(false);
const duplicate = ref<boolean>(false);
const sort = {
  state: ref(createSortState<Artist>('name')),
  field: '' as keyof Artist,
};
const emptyRecordMessage = 'No artists available. Sync your library.';

const artists = computed(() => {
  let records = artistsStore.artists;
  records = filterByIdentificationStatus(records, identified.value, unidentified.value) as Artist[];
  records = filterSearch(records, search.value) as Artist[];
  records = filterDate(records, startDate.value, endDate.value) as Artist[];
  records = filterDuplicate(records, duplicate.value) as Artist[];
  records = orderByField(records, sort.field, sort.state.value.direction);
  return records;
});

const handleSearch = (searchInput: string) => (search.value = searchInput.trim());
const handleStartDateChange = (dateInput: string) => (startDate.value = dateInput.trim());
const handleEndDateChange = (dateInput: string) => (endDate.value = dateInput.trim());
const handleIdentified = (checkInput: boolean) => (identified.value = checkInput);
const handleUnidentified = (checkInput: boolean) => (unidentified.value = checkInput);
const handleDupplicate = (checkInput: boolean) => (duplicate.value = checkInput);
const handleSync = async () => {
  try {
    await artistsStore.ArtistsSync();
    toast.success('Artists synced.');
  } catch {
    toast.error("Couldn't sync artists. Please try again.");
  }
};
const handleSort = (field: keyof Artist) => {
  sort.state.value = toggleSort(sort.state.value, field);
  sort.field = field;
};
onMounted(async () => {
  try {
    await artistsStore.ArtistsLoad();
  } catch {
    toast.error("Couldn't load artists. Please try again.");
  }
});
</script>
