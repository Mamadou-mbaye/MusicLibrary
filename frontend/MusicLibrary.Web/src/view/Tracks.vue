<template>
  <div class="container">
    <header class="page-header">
      <h1>Tracks</h1>
    </header>
    <div class="sync_records">
      <div>Tracks count: {{ tracks.length }}</div>
      <button @click="handleSync" class="btn-sync">Sync tracks</button>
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
      <TracksTable
        :tracks="tracks"
        @handle-sort="handleSort"
        :showActionsCol="true"
        v-if="tracks.length > 0"
      />
      <LoadingForm
        v-else
        :isLoading="tracksStore.isLoading"
        :recordName="'tracks'"
        :emptyRecordMessage="emptyRecordMessage"
      />
    </div>
  </div>
</template>
<style scoped></style>
<script setup lang="ts">
import { ref, onMounted, computed } from 'vue';
import { useRoute } from 'vue-router';
import { useToast } from 'vue-toastification';
import type { Track } from '@/types/track';
import { useTracksStore } from '@/stores/tracks';
import {
  filterSearch,
  filterDate,
  filterArtist,
  filterAlbum,
  filterByIdentificationStatus,
  filterDuplicate,
} from '@/utils/filters';
import { createSortState, orderByField, toggleSort } from '@/utils/sort';
import SearchForm from '@/components/SearchForm.vue';
import DateForm from '@/components/DateForm.vue';
import CheckForm from '@/components/CheckForm.vue';
import DupCheckForm from '@/components/DupCheckForm.vue';
import TracksTable from '@/components/layout/TracksTable.vue';
import LoadingForm from '@/components/LoadingForm.vue';

const toast = useToast();
const tracksStore = useTracksStore();

const search = ref<string>('');
const startDate = ref<string>('');
const endDate = ref<string>('');
const identified = ref<boolean>(false);
const unidentified = ref<boolean>(false);
const duplicate = ref<boolean>(false);
const sort = {
  state: ref(createSortState<Track>('title')),
  field: '' as keyof Track,
};
const emptyRecordMessage = 'No tracks available. Sync your library.';

const tracks = computed(() => {
  let records = tracksStore.tracks;
  records = filterByIdentificationStatus(records, identified.value, unidentified.value) as Track[];
  records = filterArtist(records, artistId.value) as Track[];
  records = filterAlbum(records, albumId.value) as Track[];
  records = filterSearch(records, search.value) as Track[];
  records = filterDate(records, startDate.value, endDate.value) as Track[];
  records = filterDuplicate(records, duplicate.value) as Track[];
  records = orderByField(records, sort.field, sort.state.value.direction);
  return records;
});

const route = useRoute();
const artistId = computed(() => {
  const id = route.params.artistId;
  return typeof id === 'string' ? Number(id) : null;
});
const albumId = computed(() => {
  const id = route.params.albumId;
  return typeof id === 'string' ? Number(id) : null;
});

const handleSearch = (searchInput: string) => (search.value = searchInput);
const handleStartDateChange = (dateInput: string) => (startDate.value = dateInput);
const handleEndDateChange = (dateInput: string) => (endDate.value = dateInput);
const handleIdentified = (checkInput: boolean) => (identified.value = checkInput);
const handleUnidentified = (checkInput: boolean) => (unidentified.value = checkInput);
const handleDupplicate = (checkInput: boolean) => (duplicate.value = checkInput);
const handleSync = async () => {
  try {
    await tracksStore.TracksSync();
    toast.success('Tracks synced.');
  } catch {
    toast.error("Couldn't sync tracks. Please try again.");
  }
};
const handleSort = (field: keyof Track) => {
  sort.state.value = toggleSort(sort.state.value, field);
  sort.field = field;
};

onMounted(async () => {
  try {
    await tracksStore.TracksLoad();
  } catch {
    toast.error("Couldn't load tracks. Please try again.");
  }
});
</script>
